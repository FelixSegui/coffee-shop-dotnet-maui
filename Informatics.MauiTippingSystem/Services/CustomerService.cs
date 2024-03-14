using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Exceptions;
using Informatics.MauiTippingSystem.Models;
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

    public async Task<IEnumerable<Customer>> GetCustomersAsync()
    {
        return await _context.Customers.ToListAsync();
    }

    public async Task<Customer> GetCustomerAsync(int customerId)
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
        _context.Entry(customer).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> DeleteCustomerAsync(int customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        {
            throw new NotFoundException($"Customer with Id {customerId} not found.");
        }
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<List<Customer>> ShowAllCustomersAsync()
    {
        await Task.Delay(100); 
        return await _context.Customers.ToListAsync();   
    }





}
