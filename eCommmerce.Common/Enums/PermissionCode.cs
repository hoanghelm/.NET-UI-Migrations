namespace eCommmerce.Common.Enums;

public static class PermissionCode
{
    public const string ProductView = "product-view";
    public const string ProductCreate = "product-create";
    public const string ProductEdit = "product-edit";
    public const string ProductDelete = "product-delete";
    public const string CartView = "cart-view";
    public const string CartCheckout = "cart-checkout";
    public const string OrderView = "order-view";
    public const string OrderVerify = "order-verify";
    public const string OrderApprove = "order-approve";
    public const string ReportCreate = "report-create";
    public const string ReportExport = "report-export";
    public const string UserManage = "user-manage";

    public static readonly string[] All =
    {
        ProductView, ProductCreate, ProductEdit, ProductDelete,
        CartView, CartCheckout,
        OrderView, OrderVerify, OrderApprove,
        ReportCreate, ReportExport,
        UserManage
    };
}
