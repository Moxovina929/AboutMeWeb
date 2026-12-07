using AboutMeWeb.Common;
using AboutMeWeb.Models;

namespace AboutMeWeb.Services
{
    public interface IReviewService
    {
        Task<PaginatedList<Review>> GetPagedAsync(string? search, int? rating, int page, int pageSize);
        Task<List<Review>> GetLatestAsync(int count);
        Task<Review?> GetUserReviewAsync(int id, string userId);
        Task<int> GetCountAsync();
        Task<double> GetAverageRatingAsync();
        Task CreateAsync(Review review);
        Task UpdateAsync(int id, int rating, string comment);
        Task DeleteAsync(int id);
    }
}
