using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Storefront.Controllers;

[Area("Storefront")]
[Authorize]
public class OrderController : Controller
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public IActionResult MyOrders() => View();

    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _orderService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();
        return View(result.Data);
    }
}
