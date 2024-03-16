using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Informatics.MauiTippingSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using Informatics.MauiTippingSystem.Exceptions;

namespace Informatics.MauiTippingSystem.Services;
public class OrderService : IOrderService
{
    private readonly TippingSystemContext _context;
    public OrderService(TippingSystemContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetOrdersAsync()
    {
        return await _context.Orders.AsNoTracking().ToListAsync();
    }

    public async Task<Order> GetOrderAsync(int orderId)
    {
        // Eagerly load the OrderProducts and their related Product entities
        var order = await _context.Orders
                                  .AsNoTracking()
                                  .Include(o => o.OrderProducts)
                                      .ThenInclude(op => op.Product) // Ensure you have a navigation property named 'Product' in your OrderProduct entity
                                  .FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order == null)
        {
            throw new NotFoundException($"Order with Id {orderId} not found.");
        }
        return order;
    }

    public async Task<Order> SaveOrderAsync(Order order)
    {
        if (order.TipAmount.HasValue && order.TipAmount.Value < 0)
        {
            throw new ArgumentException("Tip amount cannot be negative.");
        }

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }


    public async Task<Order> UpdateOrderAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
        return order;
    }
    public async Task<Order> DeleteOrderAsync(int orderId)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId);
        if (order == null)
        {
            throw new NotFoundException($"Order with Id {orderId} not found.");
        }
        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId)
    {
        return await _context.Orders
                             .Where(o => o.CustomerId == customerId)
                             .ToListAsync();
    }


    public async Task CalculateAndUpdateTipsPerFarmAsync(int orderId)
    {
        var order = await _context.Orders
                                  .Include(o => o.OrderProducts)
                                      .ThenInclude(op => op.Product)
                                          .ThenInclude(p => p.Farm)
                                  .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null || !order.TipAmount.HasValue)
        {
            throw new ArgumentException("Order not found or no tip amount set.");
        }

        var tipPerProduct = order.TipAmount.Value / order.OrderProducts.Count;
        var tipsPerFarm = new Dictionary<int, decimal>();

        // Calculate tips for each farm
        foreach (var orderProduct in order.OrderProducts)
        {
            var farmId = orderProduct.Product.FarmId;
            if (tipsPerFarm.ContainsKey(farmId))
            {
                tipsPerFarm[farmId] += tipPerProduct;
            }
            else
            {
                tipsPerFarm.Add(farmId, tipPerProduct);
            }
        }
        // Update the total tips for each farm
        var involvedFarmIds = tipsPerFarm.Keys.ToList();
        var involvedFarms = await _context.Farms
                                          .Where(f => involvedFarmIds.Contains(f.FarmId))
                                          .ToDictionaryAsync(f => f.FarmId, f => f);

        // Update the farms
        foreach (var farmTip in tipsPerFarm)
        {
            if (involvedFarms.TryGetValue(farmTip.Key, out var farm))
            {
                farm.TotalTip = (farm.TotalTip ?? 0) + farmTip.Value;
                _context.Farms.Update(farm); // This line is technically optional with EF tracking
            }
        }
        await _context.SaveChangesAsync();
    }



}

