using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Exceptions;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiTippingSystem.Services;
public class FarmService : IFarmService
{
    private readonly TippingSystemContext _context;
    public FarmService(TippingSystemContext context)
    {
        _context = context;
    }



    public async Task<Farm> SaveFarmAsync(Farm farm)
    {
        _context.Farms.Add(farm);
        await _context.SaveChangesAsync();
        return farm;
    }




    public async Task<Farm> DeleteFarmAsync(string name)
    {
        var farm = await _context.Farms.FirstOrDefaultAsync(f => f.FarmName == name);
        if (farm == null)
        {
            // Consider throwing a NotFoundException here
            throw new NotFoundException($"Farm with name '{name}' not found.");
        }
        _context.Farms.Remove(farm);
        await _context.SaveChangesAsync();
        return farm;
    }


    public async Task<Farm> GetFarmAsync(string name)
    {
        return await _context.Farms.FirstOrDefaultAsync(f => f.FarmName == name);
    }

    public async Task<IEnumerable<Farm>> GetFarmsAsync()
    {
        return await _context.Farms.ToListAsync();
    }



    public async Task<Farm> UpdateFarmAsync(Farm farm)
    {
        _context.Entry(farm).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return farm;
    }

    public async Task<decimal> CalculateTotalTipsForFarmAsync(int farmId)
    {
        try
        {
            var totalTips = await _context.Orders
                .SelectMany(o => o.OrderProducts)
                .Where(op => op.Product.FarmId == farmId)
                .SumAsync(op => op.Order.TipAmount ?? 0); // Coalesce null to 0

            return totalTips;
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while calculating the total tips for the farm.", ex);
        }
    }

}
