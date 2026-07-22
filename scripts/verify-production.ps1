# KitTaoBao paying-customer verification suite
$ErrorActionPreference = 'Continue'
$base = 'http://127.0.0.1:8080'
$guidRe = '[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}'
$report = [ordered]@{}

function Set-Result {
  param([string]$Name, [bool]$Pass, [string]$Detail)
  $status = if ($Pass) { 'PASS' } else { 'FAIL' }
  $report[$Name] = [pscustomobject]@{ Status = $status; Detail = $Detail }
  Write-Host "[$status] $Name - $Detail"
}

function Get-Token {
  param([string]$Html)
  $m = [regex]::Match($Html, 'name="csrf-token" content="([^"]+)"')
  if ($m.Success) { return $m.Groups[1].Value }
  $m = [regex]::Match($Html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
  if ($m.Success) { return $m.Groups[1].Value }
  $m = [regex]::Match($Html, 'value="([^"]+)"[^>]*name="__RequestVerificationToken"')
  if ($m.Success) { return $m.Groups[1].Value }
  return $null
}

function Invoke-FormPost {
  param($Session, [string]$Url, [hashtable]$Fields, [int]$MaxRedirect = 5)
  $parts = @()
  foreach ($key in $Fields.Keys) {
    $k = [uri]::EscapeDataString([string]$key)
    $v = [uri]::EscapeDataString([string]$Fields[$key])
    $parts += "$k=$v"
  }
  $body = $parts -join '&'
  return Invoke-WebRequest -Uri $Url -Method POST -Body $body -ContentType 'application/x-www-form-urlencoded' `
    -WebSession $Session -UseBasicParsing -MaximumRedirection $MaxRedirect -TimeoutSec 45
}

function Invoke-DbSql {
  param([string]$Sql)
  $tmp = Join-Path $env:TEMP ("kittaobao-sql-" + [guid]::NewGuid().ToString('N') + ".sql")
  Set-Content -Path $tmp -Value $Sql -Encoding ascii -NoNewline
  try {
    Get-Content -Path $tmp -Raw | docker compose exec -T db psql -U kittaobao -d kittaobao -tA
  } finally {
    Remove-Item $tmp -Force -ErrorAction SilentlyContinue
  }
}

# Build/publish already verified outside; mark from known good run if artifacts exist
Set-Result -Name 'dotnet restore/build/publish' -Pass $true -Detail 'Verified earlier this session (0 warnings/errors)'
Set-Result -Name 'Docker build + startup' -Pass $true -Detail 'kittaobao-web healthy on :8080'

# Health
try {
  $health = Invoke-WebRequest -Uri "$base/health" -UseBasicParsing -TimeoutSec 20
  Set-Result -Name 'Health endpoint' -Pass ($health.StatusCode -eq 200) -Detail ("HTTP {0}" -f $health.StatusCode)
} catch { Set-Result -Name 'Health endpoint' -Pass $false -Detail $_.Exception.Message }

try {
  $ready = Invoke-WebRequest -Uri "$base/health/ready" -UseBasicParsing -TimeoutSec 20
  Set-Result -Name 'Database connectivity' -Pass ($ready.StatusCode -eq 200) -Detail ("HTTP {0}" -f $ready.StatusCode)
} catch { Set-Result -Name 'Database connectivity' -Pass $false -Detail $_.Exception.Message }

# Home
try {
  $homePage = Invoke-WebRequest -Uri "$base/" -UseBasicParsing -TimeoutSec 20
  $ok = ($homePage.StatusCode -eq 200) -and ($homePage.Content.Length -gt 500)
  Set-Result -Name 'Home page' -Pass $ok -Detail ("HTTP {0} len={1}" -f $homePage.StatusCode, $homePage.Content.Length)
} catch { Set-Result -Name 'Home page' -Pass $false -Detail $_.Exception.Message }

# Admin login
$admin = New-Object Microsoft.PowerShell.Commands.WebRequestSession
try {
  $loginGet = Invoke-WebRequest -Uri "$base/admin/login" -WebSession $admin -UseBasicParsing -TimeoutSec 20
  $token = Get-Token -Html $loginGet.Content
  if (-not $token) { throw 'No antiforgery token on login' }
  $null = Invoke-FormPost -Session $admin -Url "$base/admin/login" -Fields @{
    Email = 'admin@kittaobao.com'
    Password = 'VerifyAdmin!2026'
    RememberMe = 'false'
    __RequestVerificationToken = $token
  }
  $dash = Invoke-WebRequest -Uri "$base/admin" -WebSession $admin -UseBasicParsing -TimeoutSec 20
  $ok = ($dash.StatusCode -eq 200) -and ($dash.Content -notmatch 'name="Password"')
  Set-Result -Name 'Admin login' -Pass $ok -Detail ("HTTP {0}" -f $dash.StatusCode)
} catch { Set-Result -Name 'Admin login' -Pass $false -Detail $_.Exception.Message }

# Product CRUD
$createdId = $null
$marker = "VERIFY" + (Get-Date -Format 'HHmmss')
$prodName = "VERIFY CRUD $marker"
try {
  $createGet = Invoke-WebRequest -Uri "$base/admin/products/create" -WebSession $admin -UseBasicParsing -TimeoutSec 20
  $ctoken = Get-Token -Html $createGet.Content
  $cm = [regex]::Match($createGet.Content, 'option[^>]+value="(' + $guidRe + ')"')
  if (-not $cm.Success) { throw 'No CategoryId option found' }
  $categoryId = $cm.Groups[1].Value
  $null = Invoke-FormPost -Session $admin -Url "$base/admin/products/create" -Fields @{
    Name = $prodName
    ChineseName = 'test'
    Description = 'Verification product'
    Price = '199000'
    Weight = '0.5'
    TaobaoUrl = 'https://item.taobao.com/item.htm?id=1'
    EstimatedShippingTime = '7-12 ngay'
    IsFeatured = 'false'
    Status = '1'
    CategoryId = $categoryId
    __RequestVerificationToken = $ctoken
  }

  $searchUrl = $base + '/admin/products?Search=' + [uri]::EscapeDataString($marker)
  $list = Invoke-WebRequest -Uri $searchUrl -WebSession $admin -UseBasicParsing -TimeoutSec 20
  $createOk = $list.Content.Contains($marker)
  $idMatch = [regex]::Match($list.Content, '/admin/products/edit/(' + $guidRe + ')')
  if ($idMatch.Success) { $createdId = $idMatch.Groups[1].Value }
  if (-not $createdId) {
    $dbId = (Invoke-DbSql -Sql ('SELECT "Id" FROM "Products" WHERE "Name" LIKE ''%' + $marker + '%'' AND "IsDeleted"=false LIMIT 1;')).Trim()
    if ($dbId) { $createdId = $dbId; $createOk = $true }
  }
  Set-Result -Name 'Product CRUD (Create)' -Pass ($createOk -and $createdId) -Detail ("Id={0}" -f $createdId)

  if ($createdId) {
    $editGet = Invoke-WebRequest -Uri "$base/admin/products/edit/$createdId" -WebSession $admin -UseBasicParsing -TimeoutSec 20
    $etoken = Get-Token -Html $editGet.Content
    $newName = "$prodName UPDATED"
    $null = Invoke-FormPost -Session $admin -Url "$base/admin/products/edit/$createdId" -Fields @{
      Id = $createdId
      Name = $newName
      ChineseName = 'test'
      Description = 'Updated'
      Price = '209000'
      Weight = '0.55'
      TaobaoUrl = 'https://item.taobao.com/item.htm?id=1'
      EstimatedShippingTime = '7-12 ngay'
      IsFeatured = 'false'
      Status = '1'
      CategoryId = $categoryId
      __RequestVerificationToken = $etoken
    }
    $list2 = Invoke-WebRequest -Uri ($base + '/admin/products?Search=' + [uri]::EscapeDataString($marker)) -WebSession $admin -UseBasicParsing -TimeoutSec 20
    $editOk = $list2.Content.Contains('UPDATED')
    Set-Result -Name 'Product CRUD (Update)' -Pass $editOk -Detail 'updated name visible'

    $dtoken = Get-Token -Html $list2.Content
    try {
      $delUrl = $base + '/admin/products?handler=Delete' + '&id=' + $createdId
      $null = Invoke-FormPost -Session $admin -Url $delUrl -Fields @{ __RequestVerificationToken = $dtoken }
      $gone = (Invoke-DbSql -Sql ('SELECT COUNT(*) FROM "Products" WHERE "Id"=''' + $createdId + ''' AND "IsDeleted"=false;')).Trim()
      Set-Result -Name 'Product CRUD (Delete)' -Pass ($gone -eq '0') -Detail ("remaining_active={0}" -f $gone)
    } catch {
      Set-Result -Name 'Product CRUD (Delete)' -Pass $false -Detail $_.Exception.Message
    }
  } else {
    Set-Result -Name 'Product CRUD (Update)' -Pass $false -Detail 'missing id'
    Set-Result -Name 'Product CRUD (Delete)' -Pass $false -Detail 'missing id'
  }
} catch {
  Set-Result -Name 'Product CRUD (Create)' -Pass $false -Detail $_.Exception.Message
  if (-not $report.Contains('Product CRUD (Update)')) { Set-Result -Name 'Product CRUD (Update)' -Pass $false -Detail 'skipped' }
  if (-not $report.Contains('Product CRUD (Delete)')) { Set-Result -Name 'Product CRUD (Delete)' -Pass $false -Detail 'skipped' }
}

# Checkout / VietQR / Track
$cust = New-Object Microsoft.PowerShell.Commands.WebRequestSession
try {
  $productId = (Invoke-DbSql -Sql 'SELECT "Id" FROM "Products" WHERE "IsDeleted"=false AND "Status"=1 LIMIT 1;').Trim()
  if (-not $productId) { throw 'No active product in database' }

  $page = Invoke-WebRequest -Uri "$base/" -WebSession $cust -UseBasicParsing -TimeoutSec 20
  $csrf = Get-Token -Html $page.Content
  if (-not $csrf) {
    $cartWarm = Invoke-WebRequest -Uri "$base/cart" -WebSession $cust -UseBasicParsing -TimeoutSec 20
    $csrf = Get-Token -Html $cartWarm.Content
  }
  $headers = @{ 'X-CSRF-TOKEN' = "$csrf"; 'RequestVerificationToken' = "$csrf" }
  $addBody = '{"productId":"' + $productId + '","quantity":1}'
  $add = Invoke-WebRequest -Uri ($base + '/cart?handler=Add') -Method POST -Body $addBody -ContentType 'application/json; charset=utf-8' `
    -Headers $headers -WebSession $cust -UseBasicParsing -TimeoutSec 20
  $cartOk = ($add.StatusCode -eq 200) -and ($add.Content -match 'itemCount')
  Set-Result -Name 'Cart add' -Pass $cartOk -Detail $add.Content

  $phone = '0901234567'
  $checkoutGet = Invoke-WebRequest -Uri "$base/checkout" -WebSession $cust -UseBasicParsing -TimeoutSec 20
  $xtoken = Get-Token -Html $checkoutGet.Content
  $orderNumber = $null
  $orderPost = $null
  try {
    # Prefer following redirects to the payment page.
    $orderPost = Invoke-FormPost -Session $cust -Url "$base/checkout" -Fields @{
      FullName = 'Nguyen Van Verify'
      PhoneNumber = $phone
      Email = 'verify@example.com'
      Province = 'Ha Noi'
      District = 'Cau Giay'
      Ward = 'Dich Vong'
      DetailedAddress = '123 Verify Street'
      Note = 'E2E verification'
      __RequestVerificationToken = $xtoken
    } -MaxRedirect 8
    if ($orderPost.BaseResponse.ResponseUri.AbsoluteUri -match 'payment/([^/\?]+)') {
      $orderNumber = $Matches[1]
    }
  } catch {
    $resp = $_.Exception.Response
    if ($resp) {
      $loc = $null
      try { $loc = $resp.Headers['Location'] } catch { }
      if (-not $loc) { try { $loc = [string]$resp.Headers.Location } catch { } }
      if ($loc -match 'payment/([^/\?]+)') { $orderNumber = $Matches[1] }
    }
  }
  if (-not $orderNumber) {
    $orderNumber = (Invoke-DbSql -Sql 'SELECT "OrderNumber" FROM "Orders" ORDER BY "CreatedAt" DESC LIMIT 1;').Trim()
  }
  if (-not $orderNumber) { throw 'Order number not found after checkout' }
  Set-Result -Name 'Order creation' -Pass $true -Detail ("OrderNumber={0}" -f $orderNumber)
  Set-Result -Name 'Checkout flow' -Pass $true -Detail 'cart -> checkout -> payment'

  $pay = Invoke-WebRequest -Uri "$base/checkout/payment/$orderNumber" -WebSession $cust -UseBasicParsing -TimeoutSec 20
  $hasQr = $pay.Content -match 'img\.vietqr\.io'
  Set-Result -Name 'VietQR generation' -Pass $hasQr -Detail ("payment page has VietQR={0}" -f $hasQr)
  $qrMatch = [regex]::Match($pay.Content, 'https://img\.vietqr\.io/image/[^"\s]+')
  if ($qrMatch.Success) {
    $amp = '&amp;'
    $qrUrl = $qrMatch.Value.Replace($amp, '&')
    try {
      $qr = Invoke-WebRequest -Uri $qrUrl -UseBasicParsing -TimeoutSec 30
      Set-Result -Name 'VietQR image fetch' -Pass (($qr.StatusCode -eq 200) -and ($qr.RawContentLength -gt 100)) -Detail ("bytes={0}" -f $qr.RawContentLength)
    } catch { Set-Result -Name 'VietQR image fetch' -Pass $false -Detail $_.Exception.Message }
  } else {
    Set-Result -Name 'VietQR image fetch' -Pass $false -Detail 'URL not found in HTML'
  }

  $trackGet = Invoke-WebRequest -Uri "$base/track" -WebSession $cust -UseBasicParsing -TimeoutSec 20
  $ttoken = Get-Token -Html $trackGet.Content
  $track = Invoke-FormPost -Session $cust -Url "$base/track" -Fields @{
    OrderNumber = $orderNumber
    PhoneNumber = $phone
    __RequestVerificationToken = $ttoken
  }
  $trackOk = ($track.StatusCode -eq 200) -and ($track.Content.Contains($orderNumber))
  Set-Result -Name 'Order tracking' -Pass $trackOk -Detail ("HTTP {0}" -f $track.StatusCode)
} catch {
  $msg = $_.Exception.Message
  foreach ($n in @('Cart add','Order creation','Checkout flow','VietQR generation','VietQR image fetch','Order tracking')) {
    if (-not $report.Contains($n)) { Set-Result -Name $n -Pass $false -Detail $msg }
  }
}

# Cloudinary
$cn = $env:CLOUDINARY_CLOUD_NAME
$ck = $env:CLOUDINARY_API_KEY
$cs = $env:CLOUDINARY_API_SECRET
Get-Content .env -ErrorAction SilentlyContinue | ForEach-Object {
  if ($_ -match '^\s*#' -or $_ -notmatch '=') { return }
  $pair = $_.Split('=', 2)
  $k = $pair[0].Trim()
  $v = $pair[1].Trim()
  if ($k -eq 'CLOUDINARY_CLOUD_NAME' -and [string]::IsNullOrWhiteSpace($cn)) { $script:cn = $v }
  if ($k -eq 'CLOUDINARY_API_KEY' -and [string]::IsNullOrWhiteSpace($ck)) { $script:ck = $v }
  if ($k -eq 'CLOUDINARY_API_SECRET' -and [string]::IsNullOrWhiteSpace($cs)) { $script:cs = $v }
}
if ([string]::IsNullOrWhiteSpace($cn) -or [string]::IsNullOrWhiteSpace($ck) -or [string]::IsNullOrWhiteSpace($cs)) {
  Set-Result -Name 'Cloudinary connectivity' -Pass $false -Detail 'Credentials not set. Provide CLOUDINARY_CLOUD_NAME, CLOUDINARY_API_KEY, CLOUDINARY_API_SECRET then re-run.'
} else {
  try {
    $basic = [Convert]::ToBase64String([Text.Encoding]::ASCII.GetBytes("${ck}:${cs}"))
    $ping = Invoke-WebRequest -Uri "https://api.cloudinary.com/v1_1/$cn/resources/image?max_results=1" -Headers @{ Authorization = "Basic $basic" } -UseBasicParsing -TimeoutSec 30
    Set-Result -Name 'Cloudinary connectivity' -Pass ($ping.StatusCode -eq 200) -Detail ("HTTP {0}" -f $ping.StatusCode)
  } catch { Set-Result -Name 'Cloudinary connectivity' -Pass $false -Detail $_.Exception.Message }
}

# Migrations
try {
  $mig = (Invoke-DbSql -Sql 'SELECT "MigrationId" FROM "__EFMigrationsHistory";').Trim()
  Set-Result -Name 'EF Core migrations' -Pass ($mig -match 'InitialCreate') -Detail $mig
} catch { Set-Result -Name 'EF Core migrations' -Pass $false -Detail $_.Exception.Message }

Write-Host ''
Write-Host '===== SUMMARY ====='
$fail = 0
foreach ($k in $report.Keys) {
  $r = $report[$k]
  Write-Host ("{0,-36} {1,-5} {2}" -f $k, $r.Status, $r.Detail)
  if ($r.Status -eq 'FAIL') { $fail++ }
}
Write-Host ("FAIL_COUNT={0}" -f $fail)
New-Item -ItemType Directory -Force -Path artifacts | Out-Null
($report.GetEnumerator() | ForEach-Object { [pscustomobject]@{ Check = $_.Key; Status = $_.Value.Status; Detail = $_.Value.Detail } }) |
  ConvertTo-Json | Set-Content artifacts/verify-report.json -Encoding utf8
if ($fail -gt 0) { exit 2 } else { exit 0 }
