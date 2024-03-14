using Informatics.MauiTippingSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Informatics.MauiTippingSystem.Services.Contracts
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetOrdersAsync();
        Task<Order> GetOrderAsync(int orderId);
        Task<Order> SaveOrderAsync(Order order); // To save or create a new order
        Task<Order> UpdateOrderAsync(Order order);
        Task<Order> DeleteOrderAsync(int orderId);
    }
}
