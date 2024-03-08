using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services.Contracts;



public interface IResellerService
{
    Task<IEnumerable<Reseller>> GetResellersAsync();
    Task<Reseller> GetResellerAsync(string name);
    Task<Reseller> SaveResellerAsync(Reseller reseller);
    Task<Reseller> UpdateResellerAsync(Reseller reseller);
    Task<Reseller> DeleteResellerAsync(string name);
}
