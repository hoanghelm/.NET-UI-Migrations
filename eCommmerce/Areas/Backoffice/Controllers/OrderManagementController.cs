using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Backoffice.Controllers;

[Area("Backoffice")]
[Authorize]
public class OrderManagementController : Controller
{
    private readonly IOrderService _orderService;

    public OrderManagementController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public IActionResult PendingOrders() => View();
    public IActionResult VerifiedOrders() => View();
    public IActionResult AllOrders() => View();

    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _orderService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();
        return View(result.Data);
    }
}
