using AboutMeWeb.Data;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Services
{
    public class CatalogItemService : ICatalogItemService
    {
        private readonly ApplicationDbContext _context;
        public CatalogItemService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<CatalogItem>> GetAllAsync()
        {
            return await _context.CatalogItems
                .AsNoTracking()
                .OrderBy(c => c.ServiceType)
                .ToListAsync();
        }
        public async Task<CatalogItem?> GetByIdAsync(int id)
        {
            return await _context.CatalogItems
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        public async Task<CatalogItem?> GetByTypeAsync(ServiceType serviceType)
        {
            return await _context.CatalogItems
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ServiceType == serviceType);
        }
        public async Task<bool> UpdateAsync(CatalogItem item)
        {
            var existing = await _context.CatalogItems.FindAsync(item.Id);

            if (existing == null)
            {
                return false;
            }

            existing.Title = item.Title;
            existing.Description = item.Description;
            existing.BasePrice = item.BasePrice;
            existing.Icon = item.Icon;
            existing.Image = item.Image;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
