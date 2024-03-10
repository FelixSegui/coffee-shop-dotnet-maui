using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services.Contracts;

public interface ITipService
{
    Task<IEnumerable<Tip>> GetTipsAsync();
    Task<Tip> GetTipAsync(int tipId);
    Task<Tip> SaveTipAsync(Tip tip);
    Task<Tip> UpdateTipAsync(Tip tip);
    Task<Tip> DeleteTipAsync(int tipId);
}


