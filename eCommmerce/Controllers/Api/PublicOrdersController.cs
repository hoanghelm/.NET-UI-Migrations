using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers.Api;

[Route("api/public/orders")]
public class PublicOrdersController : BaseApiController
{
    private readonly IOrderService _orderService;

    public PublicOrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => ToResponse(await _orderService.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => ToResponse(await _orderService.GetByIdAsync(id));
}
