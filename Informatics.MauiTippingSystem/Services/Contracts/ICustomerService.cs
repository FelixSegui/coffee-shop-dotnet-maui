using Informatics.MauiTippingSystem.Models;


namespace Informatics.MauiTippingSystem.Services.Contracts;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> ShowAllCustomersAsync();
    Task<Customer> GetCustomerByIdAsync(int customerId);
    Task<Customer> SaveCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(Customer customer);
    Task<Customer> DeleteCustomerAsync(Customer customer);
    Task<IEnumerable<Customer>> GetCustomersAsync();
}
