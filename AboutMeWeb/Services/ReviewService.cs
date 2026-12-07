using AboutMeWeb.Common;
using AboutMeWeb.Data;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;
        public ReviewService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<PaginatedList<Review>> GetPagedAsync(string? search, int? rating, int page, int pageSize)
        {
            var query = _context.Reviews
                .Include(r => r.Service)
                .ThenInclude(s => s.User)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var text = search.Trim();

                query = query.Where(r =>
                    r.Comment.Contains(text) ||
                    r.Service.Title.Contains(text) ||
                    (r.Service.User != null && r.Service.User.UserName!.Contains(text)));
            }

            if (rating.HasValue)
            {
                query = query.Where(r => r.Rating == rating.Value);
            }

            query = query.OrderByDescending(r => r.CreatedOn).ThenByDescending(r => r.Id);

            return await PaginatedList<Review>.CreateAsync(query, page, pageSize);
        }
        public async Task<List<Review>> GetLatestAsync(int count)
        {
            return await _context.Reviews
                .Include(r => r.Service)
                .ThenInclude(s => s.User)
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedOn)
                .ThenByDescending(r => r.Id)
                .Take(count)
                .ToListAsync();
        }
        public async Task<Review?> GetUserReviewAsync(int id, string userId)
        {
            return await _context.Reviews
                .Include(r => r.Service)
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id && r.Service.UserId == userId);
        }
        public async Task<int> GetCountAsync()
        {
            return await _context.Reviews.CountAsync();
        }
        public async Task<double> GetAverageRatingAsync()
        {
            if (!await _context.Reviews.AnyAsync())
            {
                return 0;
            }

            return await _context.Reviews.AverageAsync(r => r.Rating);
        }
        public async Task CreateAsync(Review review)
        {
            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(int id, int rating, string comment)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return;
            }

            review.Rating = rating;
            review.Comment = comment;

            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return;
            }

            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();
        }
    }
}
