using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Models;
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
        var farm = await _context.Farms.FindAsync(name);
        if (farm == null)
        {
            return null;
        }
        _context.Farms.Remove(farm);
        await _context.SaveChangesAsync();
        return farm;
    }



    public async Task<Farm> GetFarmAsync(string name)
    {
        return await _context.Farms.FindAsync(name);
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
}
