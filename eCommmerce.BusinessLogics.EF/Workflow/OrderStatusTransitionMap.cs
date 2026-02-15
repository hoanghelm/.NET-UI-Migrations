using eCommmerce.Common.Enums;

namespace eCommmerce.BusinessLogics.EF.Workflow;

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
