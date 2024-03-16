using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Informatics.MauiTippingSystem.Services
{
    public class OrderProductService : IOrderProductService
    {
        private readonly TippingSystemContext _context;

        public OrderProductService(TippingSystemContext context)
        {
            _context = context;
        }

        public async Task<OrderProduct> SaveOrderProductAsync(OrderProduct orderProduct)
        {
            _context.OrderProducts.Add(orderProduct);
            await _context.SaveChangesAsync();
            return orderProduct;
        }

        public async Task<IEnumerable<OrderProduct>> GetOrderProductsByOrderIdAsync(int orderId)
        {
            return await _context.OrderProducts
                                 .Include(op => op.Order)
                                 .Include(op => op.Product)
                                 .Where(op => op.OrderId == orderId)
                                 .ToListAsync();
        }

        // Implement additional methods as needed for updating, deleting, etc.
    }
}
