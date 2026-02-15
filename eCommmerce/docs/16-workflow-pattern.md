# Topics 16: Workflow Pattern (Order Processing)

[← Previous: Service Layer Pattern](./15-service-layer.md) | [Back to Index](./README.md) | [Next: Authentication with Cookies →](./17-authentication-cookies.md)

---

## The Order Lifecycle

In this eCommerce system, orders don't just go from "placed" to "done." They move through a defined lifecycle with different people responsible at each stage:

```
Pending  →  Verified  →  Approved  →  Completed
   ↘          ↘
   Rejected   Rejected
```

- **Pending** -- customer submitted the order
- **Verified** -- warehouse staff confirmed stock is available
- **Approved** -- manager approved the order, stock is deducted
- **Rejected** -- order was rejected at any stage
- **Completed** -- order fulfilled and delivered

```csharp
public enum OrderStatus
{
    Pending = 0,
    Verified = 1,
    Approved = 2,
    Rejected = 3,
    Completed = 4
}
```

See: `../../eCommmerce.Common/Enums/OrderStatus.cs`

## The Transition Map

Not every status can transition to every other status. You can't go from Pending straight to Completed. The `OrderStatusTransitionMap` defines what's allowed:

```csharp
public static class OrderStatusTransitionMap
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Transitions = new()
    {
        [OrderStatus.Pending] = [OrderStatus.Verified, OrderStatus.Rejected],
        [OrderStatus.Verified] = [OrderStatus.Approved, OrderStatus.Rejected],
        [OrderStatus.Approved] = [OrderStatus.Completed]
    };

    public static bool IsValidTransition(OrderStatus from, OrderStatus to)
        => Transitions.TryGetValue(from, out var valid) && valid.Contains(to);
}
```

See: `../../eCommmerce.BusinessLogics.EF/Workflow/OrderStatusTransitionMap.cs`

Simple dictionary lookup. If the transition isn't in the map, it's not allowed. Want to add a new state like "Shipped"? Add one line to the dictionary.

## The Workflow Step Interface

Each transition is handled by a step -- a class that knows what to do when moving from one status to another:

```csharp
public interface IWorkflowStep
{
    OrderStatus FromStatus { get; }
    OrderStatus ToStatus { get; }
    Task<ServiceResult> ExecuteAsync(WorkflowContext context);
}
```

See: `../../eCommmerce.BusinessLogics.EF/Workflow/IWorkflowStep.cs`

The `WorkflowContext` carries everything a step needs:

```csharp
public class WorkflowContext
{
    public PurchaseRequest Order { get; set; } = null!;
    public Guid UserId { get; set; }
    public string? Notes { get; set; }
}
```

See: `../../eCommmerce.BusinessLogics.EF/Workflow/WorkflowContext.cs`

## A Real Step: VerifyOrderStep

When warehouse staff verify an order, this step runs. It checks stock availability and records the status change:

```csharp
public class VerifyOrderStep : IWorkflowStep
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;

    public OrderStatus FromStatus => OrderStatus.Pending;
    public OrderStatus ToStatus => OrderStatus.Verified;

    public async Task<ServiceResult> ExecuteAsync(WorkflowContext context)
    {
        foreach (var item in context.Order.Items)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
            if (product == null)
                return ServiceResult.Failure("Product not found for order item.");
            if (product.StockQuantity < item.Quantity)
                return ServiceResult.Failure(
                    $"Insufficient stock for '{product.Name}'. Available: {product.StockQuantity}");
        }

        context.Order.Status = OrderStatus.Verified;
        await _unitOfWork.OrderStatusHistory.AddAsync(new OrderStatusHistory
        {
            PurchaseRequestId = context.Order.Id,
            FromStatus = OrderStatus.Pending,
            ToStatus = OrderStatus.Verified,
            ChangedByUserId = context.UserId,
            Notes = context.Notes
        });

        await _unitOfWork.SaveChangesAsync();
        // ... send email notification
        return ServiceResult.Success();
    }
}
```

See: `../../eCommmerce.BusinessLogics.EF/Workflow/Steps/VerifyOrderStep.cs`

The `ApproveOrderStep` goes further -- it actually deducts stock:

```csharp
// Inside ApproveOrderStep.ExecuteAsync
foreach (var item in context.Order.Items)
{
    var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
    product.StockQuantity -= item.Quantity;
    _unitOfWork.Products.Update(product);
}
context.Order.Status = OrderStatus.Approved;
await _unitOfWork.SaveChangesAsync();
```

See: `../../eCommmerce.BusinessLogics.EF/Workflow/Steps/ApproveOrderStep.cs`

## The Workflow Service

The `OrderWorkflowService` ties it all together. It validates the transition, finds the right step, and executes it:

```csharp
public class OrderWorkflowService : IOrderWorkflowService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEnumerable<IWorkflowStep> _steps;

    public Task<ServiceResult> VerifyAsync(Guid orderId, Guid userId, string? notes)
        => ProcessAsync(orderId, userId, OrderStatus.Verified, notes);

    public Task<ServiceResult> ApproveAsync(Guid orderId, Guid userId, string? notes)
        => ProcessAsync(orderId, userId, OrderStatus.Approved, notes);

    private async Task<ServiceResult> ProcessAsync(
        Guid orderId, Guid userId, OrderStatus targetStatus, string? notes)
    {
        var order = await _unitOfWork.PurchaseRequests.GetWithDetailsAsync(orderId);
        if (order == null)
            return ServiceResult.Failure("Order not found.");

        if (!OrderStatusTransitionMap.IsValidTransition(order.Status, targetStatus))
            return ServiceResult.Failure(
                $"Cannot transition from {order.Status} to {targetStatus}.");

        var step = _steps.FirstOrDefault(s =>
            s.FromStatus == order.Status && s.ToStatus == targetStatus);

        if (step == null)
            return ServiceResult.Failure("No workflow step found for this transition.");

        var context = new WorkflowContext
        {
            Order = order, UserId = userId, Notes = notes
        };

        return await step.ExecuteAsync(context);
    }
}
```

See: `../../eCommmerce.BusinessLogics.EF/Services/OrderWorkflowService.cs`

The key line is `_steps.FirstOrDefault(...)`. All workflow steps are injected as `IEnumerable<IWorkflowStep>` via DI. The service doesn't know the concrete step classes -- it just finds the one that matches the current transition.

## How Controllers Call the Workflow

From the backoffice, a manager or warehouse staff triggers a workflow action:

```csharp
// Controller calls the workflow service
var result = await _orderWorkflowService.VerifyAsync(orderId, currentUserId, notes);
if (!result.IsSuccess) return BadRequest(result.Errors);
return Ok();
```

The controller doesn't know about stock checks, status history, or email notifications. It just calls `VerifyAsync` and checks the result.

## Why This Design is Extensible

Need to add a "Shipped" status? Here's what you'd do:

1. Add `Shipped = 5` to the `OrderStatus` enum
2. Add `[OrderStatus.Approved] = [OrderStatus.Completed, OrderStatus.Shipped]` to the transition map
3. Create a `ShipOrderStep : IWorkflowStep` class
4. Register it in DI: `services.AddScoped<IWorkflowStep, ShipOrderStep>()`

That's it. No changes to `OrderWorkflowService`. No changes to existing steps. The new step gets injected automatically and the workflow service finds it by matching `FromStatus` and `ToStatus`. Open for extension, closed for modification.

---

[← Previous: Service Layer Pattern](./15-service-layer.md) | [Back to Index](./README.md) | [Next: Authentication with Cookies →](./17-authentication-cookies.md)
