using KitTaoBao.Domain.Constants;

namespace KitTaoBao.Application.Interfaces;

public interface IVietQrService
{
    string GenerateQrUrl(
        decimal amount,
        string transferContent,
        string? bankBin = "970407",
        string? accountNo = AppConstants.BankAccountNumber,
        string? accountName = AppConstants.BankAccountName);
}
