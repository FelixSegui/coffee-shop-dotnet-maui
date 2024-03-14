using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services.Contracts;

public interface IOrderService
{
    Task<IEnumerable<Order>> GetOrdersAsync();
    Task<Order> GetOrderAsync(int orderId);
    Task<Order> SaveOrderAsync(Order order);
    Task<Order> UpdateOrderAsync(Order order);
    Task<Order> DeleteOrderAsync(int orderId);

/* tror ej denna kod behövs, den ska vara i orderservice

    public interface IOrderService
{
    Task CreateOrderAsync(Order order);
    // Other service methods...
}

public class OrderService : IOrderService
{
    public async Task CreateOrderAsync(Order order)
    {
        // Implementation to save the order to the database
    }
    // Other service methods...
}
*/
}
