using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Exceptions;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Informatics.MauiTippingSystem.Services;

public class CustomerService : ICustomerService
{
    private readonly TippingSystemContext _context;

    public CustomerService(TippingSystemContext context)
    {
        _context = context;
    }

   public async Task<bool> CustomerHasOrdersAsync(Customer customer)
        {
            return await _context.Orders.AnyAsync(o => o.CustomerId == customer.CustomerId);
        }
   
    public async Task<Customer> GetCustomerByIdAsync(int customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        {
            throw new NotFoundException($"Customer with Id {customerId} not found.");
        }
        return customer;
    }

    public async Task<Customer> SaveCustomerAsync(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        // Attempt to retrieve the existing customer to ensure it exists.
        var existingCustomer = await _context.Customers
                                             .FirstOrDefaultAsync(c => c.CustomerId == customer.CustomerId);
        if (existingCustomer == null)
        {
            throw new NotFoundException($"Customer with Id {customer.CustomerId} not found.");
        }
        // Copy the updated values to the existing entity.
        _context.Entry(existingCustomer).CurrentValues.SetValues(customer);
        {
            await _context.SaveChangesAsync();
        }
        return existingCustomer;
    }

    public async Task<IEnumerable<Customer>> GetCustomersAsync()
    {
        return await _context.Customers.ToListAsync();
    }

    public async Task<Customer> DeleteCustomerAsync(Customer customer)
    {
        if (customer == null)
        {
            throw new ArgumentNullException(nameof(customer));
        }
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<IEnumerable<Customer>> ShowAllCustomersAsync()
    {
        await Task.Delay(100);
        return await _context.Customers.ToListAsync();
    }
}
