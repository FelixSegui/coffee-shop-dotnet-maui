using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiTippingSystem.Services;


public class CustomerService : ICustomerService

{
    private TippingSystemContext _context;
    public CustomerService(TippingSystemContext context)
    {

        _context = context;
    }
    public async Task<Customer> SaveCustomerAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }
    public async Task<Customer> DeleteCustomerAsync(string name)
    {
        var customer = await _context.Customers.FindAsync(name);
        if (customer == null)
        {
            return null;
        }
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return customer;
    }
    public async Task<Customer> GetCustomerAsync(string name)
    {
        return await _context.Customers.FindAsync(name);
    }
    public async Task<IEnumerable<Customer>> GetCustomersAsync()
    {
        return await _context.Customers.ToListAsync();
    }
    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        _context.Entry(customer).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return customer;
    }
}















