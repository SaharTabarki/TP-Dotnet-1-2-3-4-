namespace ASPCoreFirstApp.Models.ViewModels;

public class CustomerListItemViewModel
{
    public string Name { get; set; } = "";
    public string? Email { get; set; }
    public string MembershipTypeName { get; set; } = "";
    public int DiscountPercent { get; set; }
}