namespace BlazorNavigationManagerNotFound.Services;

public interface ICustomerService
{
    CustomerItem? GetCustomer(int id);
}

public record CustomerItem(int CustomerId, string Name);
