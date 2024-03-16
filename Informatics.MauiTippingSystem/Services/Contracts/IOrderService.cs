using Informatics.MauiTippingSystem.Models;


namespace Informatics.MauiTippingSystem.Services.Contracts
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetOrdersAsync();
        Task<Order> GetOrderAsync(int orderId);
        Task<Order> SaveOrderAsync(Order order);
        Task<Order> UpdateOrderAsync(Order order);
        Task<Order> DeleteOrderAsync(int orderId);
        Task CalculateAndUpdateTipsPerFarmAsync(int orderId);
        Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId);
        

    }
}
