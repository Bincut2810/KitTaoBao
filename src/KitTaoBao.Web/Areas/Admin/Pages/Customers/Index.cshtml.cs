using KitTaoBao.Application.DTOs.Common;
using KitTaoBao.Application.DTOs.Customers;
using KitTaoBao.Application.Features.Customers.Queries;
using KitTaoBao.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KitTaoBao.Web.Areas.Admin.Pages.Customers;

public class IndexModel : PageModel
{
    private const int PageSize = 20;

    private readonly ISender _sender;

    public IndexModel(ISender sender)
    {
        _sender = sender;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true, Name = "p")]
    public int PageNumber { get; set; } = 1;

    public PagedResult<CustomerDto> Customers { get; private set; } = PagedResult<CustomerDto>.Empty(1, PageSize);

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Khách hàng";
        var pageNumber = PageNumber < 1 ? 1 : PageNumber;
        var paging = new PagedRequest { PageNumber = pageNumber, PageSize = PageSize };
        var result = await _sender.Send(new GetCustomersPagedQuery(paging, Search), cancellationToken);
        Customers = result.Value ?? PagedResult<CustomerDto>.Empty(pageNumber, PageSize);
    }
}
