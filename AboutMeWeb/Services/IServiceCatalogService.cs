using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;

namespace AboutMeWeb.Services
{
    public interface IServiceCatalogService
    {
        Task<PaginatedList<Service>> GetPagedAsync(string? search, ServiceType? type, OrderStatus? status, int page, int pageSize);
        Task<List<Service>> GetUserOrdersAsync(string userId);
        Task<Service?> GetUserOrderAsync(int id, string userId);
        Task<int> GetCountAsync();
        Task<int> GetCountByStatusAsync(OrderStatus status);
        Task CreateAsync(Service service);
        Task<bool> ChangeStatusAsync(int id, OrderStatus status);
        Task<bool> DeleteAsync(int id);
    }
}
