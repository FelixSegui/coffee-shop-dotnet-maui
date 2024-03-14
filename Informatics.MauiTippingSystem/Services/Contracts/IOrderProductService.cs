using Informatics.MauiTippingSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Informatics.MauiTippingSystem.Services.Contracts
{
    public interface IOrderProductService
    {
        Task<OrderProduct> AddOrderProductAsync(OrderProduct orderProduct);    
    }
}
