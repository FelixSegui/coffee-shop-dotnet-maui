using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services.Contracts;

public interface ICustomerService
{
    Task<IEnumerable<Customer>> GetCustomersAsync();
    Task<Customer> GetCustomerAsync(string name);
    Task<Customer> SaveCustomerAsync(Customer customer);
    Task<Customer> UpdateCustomerAsync(Customer customer);
    Task<Customer> DeleteCustomerAsync(string name);
}
