using eCommmerce.BusinessLogics.EF.DTOs.Orders;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers.Api;

[Route("api/orders")]
[Authorize]
public class OrdersController : BaseApiController
{
    private readonly IOrderService _orderService;
    private readonly IOrderWorkflowService _workflowService;

    public OrdersController(IOrderService orderService, IOrderWorkflowService workflowService)
    {
        _orderService = orderService;
        _workflowService = workflowService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseRequestDto dto)
        => ToResponse(await _orderService.CreateFromCartAsync(CurrentUserId, dto));

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders()
        => ToResponse(await _orderService.GetByRequesterAsync(CurrentUserId));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => ToResponse(await _orderService.GetByIdAsync(id));

    [HttpGet]
    [Authorize(Roles = "Admin,Manager,Warehouse")]
    public async Task<IActionResult> GetAll()
        => ToResponse(await _orderService.GetAllAsync());

    [HttpGet("pending")]
    [Authorize(Policy = PolicyNames.CanVerifyOrders)]
    public async Task<IActionResult> GetPending()
        => ToResponse(await _orderService.GetPendingForWarehouseAsync());

    [HttpGet("verified")]
    [Authorize(Policy = PolicyNames.CanApproveOrders)]
    public async Task<IActionResult> GetVerified()
        => ToResponse(await _orderService.GetVerifiedForManagerAsync());

    [HttpPost("{id:guid}/verify")]
    [Authorize(Policy = PolicyNames.CanVerifyOrders)]
    public async Task<IActionResult> Verify(Guid id, [FromBody] ProcessOrderDto dto)
        => ToResponse(await _workflowService.VerifyAsync(id, CurrentUserId, dto.Notes));

    [HttpPost("{id:guid}/approve")]
    [Authorize(Policy = PolicyNames.CanApproveOrders)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] ProcessOrderDto dto)
        => ToResponse(await _workflowService.ApproveAsync(id, CurrentUserId, dto.Notes));

    [HttpPost("{id:guid}/reject")]
    [Authorize(Roles = "Admin,Manager,Warehouse")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] ProcessOrderDto dto)
        => ToResponse(await _workflowService.RejectAsync(id, CurrentUserId, dto.Notes));
}
