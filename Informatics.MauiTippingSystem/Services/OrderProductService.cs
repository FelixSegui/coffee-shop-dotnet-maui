using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;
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

        public async Task<OrderProduct> AddOrderProductAsync(OrderProduct orderProduct)
        {
        
            _context.OrderProducts.Add(orderProduct);
            await _context.SaveChangesAsync();
            return orderProduct;
        }

        Task<OrderProduct> IOrderProductService.AddOrderProductAsync(OrderProduct orderProduct)
        {
            throw new NotImplementedException();
        }

    }
}
