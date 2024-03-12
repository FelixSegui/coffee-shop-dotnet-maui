using Informatics.MauiTippingSystem.Contexts;
using Informatics.MauiTippingSystem.Exceptions;
using Informatics.MauiTippingSystem.Models;
using Informatics.MauiTippingSystem.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiTippingSystem.Services;

public class ResellerService : IResellerService
{

    private readonly TippingSystemContext _context;

    public ResellerService(TippingSystemContext context)
    {
        _context = context;


    }

    public async Task<Reseller> SaveResellerAsync(Reseller reseller)
    {
        _context.Resellers.Add(reseller);
        await _context.SaveChangesAsync();
        return reseller;
    }

    public async Task<Reseller> DeleteResellerAsync(int resellerId)
    {
        var reseller = await _context.Resellers.FindAsync(resellerId);
        if (reseller == null)
        {
            throw new NotFoundException($"Reseller with Id {resellerId} not found.");

        }
        _context.Resellers.Remove(reseller);
        await _context.SaveChangesAsync();
        return reseller;
    }


    public async Task<Reseller> GetResellerAsync(int resellerId)
    {
        var reseller = await _context.Resellers.FindAsync(resellerId);
        if (reseller == null)
        {
            throw new NotFoundException($"Reseller with Id {resellerId} not found.");
        }
        return reseller;
    }

    public async Task<IEnumerable<Reseller>> GetResellersAsync()
    {
        return await _context.Resellers.ToListAsync();
    }

    public async Task<Reseller> UpdateResellerAsync(Reseller reseller)
    {
        _context.Entry(reseller).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return reseller;
    }
}
