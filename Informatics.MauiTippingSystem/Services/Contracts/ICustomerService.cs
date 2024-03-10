using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetCustomersAsync();
    Task<Customer> GetCustomerAsync(int CustomerId);
    Task<Customer> SaveCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(Customer customer);
    Task<Customer> DeleteCustomerAsync(int customerId);
}
