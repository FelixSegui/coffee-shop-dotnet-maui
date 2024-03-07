using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services.Contracts;

public interface ITipService
{
    Task<IEnumerable<Tip>> GetTipsAsync();
    Task<Tip> GetTipAsync(string name);
    Task<Tip> SaveTipAsync(Tip tip);
    Task<Tip> UpdateTipAsync(Tip tip);
    Task<Tip> DeleteTipAsync(string name);
}


