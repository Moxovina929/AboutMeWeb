using AboutMeWeb.Data;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Tests
{
    public static class TestDb
    {
        public static ApplicationDbContext Create()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            return context;
        }

        public static ApplicationUser AddUser(ApplicationDbContext context, string userName)
        {
            var user = new ApplicationUser
            {
                UserName = userName,
                Email = $"{userName}@test.com"
            };

            context.Users.Add(user);
            context.SaveChanges();

            return user;
        }

        public static Service AddOrder(
            ApplicationDbContext context,
            string? userId,
            ServiceType type = ServiceType.Website,
            OrderStatus status = OrderStatus.Pending,
            string title = "Website creation",
            string description = "Test order description",
            int daysAgo = 0)
        {
            var order = new Service
            {
                Title = title,
                Description = description,
                Price = 100m,
                ServiceType = type,
                Tier = ServiceTier.Basic,
                Status = status,
                CreatedOn = DateTime.Now.AddDays(-daysAgo),
                UserId = userId
            };

            context.Services.Add(order);
            context.SaveChanges();

            return order;
        }

        public static Review AddReview(ApplicationDbContext context, int serviceId, int rating, string comment = "Good work, thank you!")
        {
            var review = new Review
            {
                ServiceId = serviceId,
                Rating = rating,
                Comment = comment,
                CreatedOn = DateTime.Now
            };

            context.Reviews.Add(review);
            context.SaveChanges();

            return review;
        }
    }
}
