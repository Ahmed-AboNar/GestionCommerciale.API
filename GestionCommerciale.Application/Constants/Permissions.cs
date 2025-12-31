namespace GestionCommerciale.Application.Constants;

public static class Permissions
{
    public const string ProductsCreate = "Products.Create";
    public const string ProductsRead = "Products.Read";
    public const string ProductsUpdate = "Products.Update";
    public const string ProductsDelete = "Products.Delete";

    public const string SalesCreate = "Sales.Create";
    public const string SalesRead = "Sales.Read";

    public const string PurchasesCreate = "Purchases.Create";
    public const string PurchasesRead = "Purchases.Read";

    public const string ReportsView = "Reports.View";
    public const string UsersManage = "Users.Manage";

    public static List<string> AllPermissions => new()
    {
        ProductsCreate, ProductsRead, ProductsUpdate, ProductsDelete,
        SalesCreate, SalesRead,
        PurchasesCreate, PurchasesRead,
        ReportsView,
        UsersManage
    };
}
