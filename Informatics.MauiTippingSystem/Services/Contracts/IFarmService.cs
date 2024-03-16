using Informatics.MauiTippingSystem.Models;

namespace Informatics.MauiTippingSystem.Services.Contracts;


public interface IFarmService
{
    Task<IEnumerable<Farm>> GetFarmsAsync();
    Task<Farm> GetFarmAsync(string name);
    Task<Farm> SaveFarmAsync(Farm farm);
    Task<Farm> UpdateFarmAsync(Farm farm);
    Task<Farm> DeleteFarmAsync(string name);
}
