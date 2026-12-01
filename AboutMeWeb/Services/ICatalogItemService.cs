using AboutMeWeb.Enums;
using AboutMeWeb.Models;

namespace AboutMeWeb.Services
{
    public interface ICatalogItemService
    {
        Task<List<CatalogItem>> GetAllAsync();
        Task<CatalogItem?> GetByIdAsync(int id);
        Task<CatalogItem?> GetByTypeAsync(ServiceType serviceType);
        Task<bool> UpdateAsync(CatalogItem item);
    }
}
