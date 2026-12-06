using AboutMeWeb.Common;
using AboutMeWeb.Data;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Services
{
    public class ServiceCatalogService : IServiceCatalogService
    {
        private readonly ApplicationDbContext _context;
        public ServiceCatalogService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<PaginatedList<Service>> GetPagedAsync(string? search, ServiceType? type, OrderStatus? status, int page, int pageSize)
        {
            var query = _context.Services
                .Include(s => s.User)
                .Include(s => s.Review)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();

                query = query.Where(s =>
                    s.Title.Contains(text) ||
                    s.Description.Contains(text) ||
                    (s.User != null && s.User.UserName!.Contains(text)));
            }

            if (type.HasValue)
            {
                query = query.Where(s => s.ServiceType == type.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(s => s.Status == status.Value);
            }

            query = query.OrderByDescending(s => s.CreatedOn).ThenByDescending(s => s.Id);

            return await PaginatedList<Service>.CreateAsync(query, page, pageSize);
        }
        public async Task<List<Service>> GetUserOrdersAsync(string userId)
        {
            return await _context.Services
                .Include(s => s.Review)
                .Where(s => s.UserId == userId)
                .AsNoTracking()
                .OrderByDescending(s => s.Id)
                .ToListAsync();
        }
        public async Task<Service?> GetUserOrderAsync(int id, string userId)
        {
            return await _context.Services
                .Include(s => s.Review)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
        }
        public async Task<int> GetCountAsync()
        {
            return await _context.Services.CountAsync();
        }
        public async Task<int> GetCountByStatusAsync(OrderStatus status)
        {
            return await _context.Services.CountAsync(s => s.Status == status);
        }
        public async Task CreateAsync(Service service)
        {
            _context.Services.Add(service);

            await _context.SaveChangesAsync();
        }
        public async Task<bool> ChangeStatusAsync(int id, OrderStatus status)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return false;
            }

            service.Status = status;
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);

            if (service == null)
            {
                return false;
            }

            _context.Services.Remove(service);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
