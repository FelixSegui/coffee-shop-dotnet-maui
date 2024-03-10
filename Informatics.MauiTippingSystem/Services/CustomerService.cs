using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Models;
using Microsoft.EntityFrameworkCore;


namespace Informatics.MauiTippingSystem.Services;


public class CustomerService : ICustomerService

{
    private readonly TippingSystemContext _context;
    public CustomerService(TippingSystemContext context)
    {

        _context = context;
    }



    public async Task<Customer> SaveCustomerAsync(Customer customer)
    {
        //might be more information needded here, like setting 

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }



    public async Task<Customer> DeleteCustomerAsync(int customerId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
        { return null; }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return customer;
    }



    public async Task<Customer> GetCustomerAsync(int customerId)
    {
        return await _context.Customers.FindAsync(customerId);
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















