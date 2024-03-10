using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiTippingSystem.Services;

public class TipService : ITipService
{
    private readonly TippingSystemContext _context;

    public TipService(TippingSystemContext context)
    {
        _context = context;
    }

    public async Task<Tip> DeleteTipAsync(int tipId)
    {
        var tip = await _context.Tips.FindAsync(tipId);
        if (tip == null)
        {
            return null;
        }

        _context.Tips.Remove(tip);
        await _context.SaveChangesAsync();
        return tip;



    }

    public async Task<Tip> GetTipAsync(int tipId)
    {
        return await _context.Tips.FindAsync(tipId);
    }

    public async Task<IEnumerable<Tip>> GetTipsAsync()
    {
        return await _context.Tips.ToListAsync();
    }

    public async Task<Tip> SaveTipAsync(Tip tip)
    {
        _context.Tips.Add(tip);
        await _context.SaveChangesAsync();
        return tip;
    }

    public async Task<Tip> UpdateTipAsync(Tip tip)
    {
        _context.Entry(tip).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return tip;
    }
}
