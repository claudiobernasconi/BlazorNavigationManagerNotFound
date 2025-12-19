namespace BlazorNavigationManagerNotFound.Services;

public class CustomerService : ICustomerService
{
    public CustomerItem? GetCustomer(int id)
    {
        return id switch
        {
            1 => new CustomerItem(1, "Customer 1"),
            2 => new CustomerItem(2, "Customer 2"),
            _ => null
        };
    }
}
