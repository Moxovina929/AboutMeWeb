using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;
using AboutMeWeb.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Data.Seeding
{
    public static class DemoDataSeeder
    {
        private record DemoUser(string UserName, string Email);

        private record DemoOrder(
            string UserName,
            ServiceType Type,
            ServiceTier Tier,
            OrderStatus Status,
            int DaysAgo,
            string Description,
            int? Rating = null,
            string? Comment = null);

        private static readonly DemoUser[] Users =
        {
            new("alex_dev", "alex@demo.com"),
            new("maria", "maria@demo.com"),
            new("gamer_john", "john@demo.com")
        };

        private static readonly DemoOrder[] Orders =
        {
            new("gamer_john", ServiceType.GmodServer, ServiceTier.Hard, OrderStatus.Completed, 60,
                "DarkRP server with custom jobs and a small map.",
                5, "Server works great, my friends play every evening!"),
            new("gamer_john", ServiceType.MinecraftServer, ServiceTier.Basic, OrderStatus.Completed, 45,
                "Survival server for 10 players with basic plugins.",
                4, "Fast setup, only needed one small fix later."),
            new("alex_dev", ServiceType.Website, ServiceTier.Advanced, OrderStatus.Completed, 40,
                "Portfolio website with contact form and dark theme.",
                5, "Clean design and everything works on my phone too."),
            new("maria", ServiceType.Website, ServiceTier.Basic, OrderStatus.Completed, 30,
                "Simple landing page for my bakery.",
                4, "Nice and simple, exactly what I asked for."),
            new("alex_dev", ServiceType.AiAgentIntegration, ServiceTier.Hard, OrderStatus.Completed, 25,
                "AI assistant that answers questions about our documents.",
                5, "The bot really helps our support team."),
            new("maria", ServiceType.CustomApplication, ServiceTier.Advanced, OrderStatus.Completed, 20,
                "Small desktop app for tracking orders and stock.",
                3, "Works fine, but it took a bit longer than planned."),
            new("gamer_john", ServiceType.GmodServer, ServiceTier.Advanced, OrderStatus.InProgress, 7,
                "TTT server with custom maps and admin tools."),
            new("maria", ServiceType.MinecraftServer, ServiceTier.Advanced, OrderStatus.InProgress, 5,
                "Creative server for a school club."),
            new("alex_dev", ServiceType.CustomApplication, ServiceTier.Basic, OrderStatus.Pending, 2,
                "Console tool for renaming photos by date."),
            new("maria", ServiceType.AiAgentIntegration, ServiceTier.Basic, OrderStatus.Cancelled, 12,
                "Chat bot for social media, cancelled by client.")
        };

        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            var context = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            var password = configuration["DemoAccounts:Password"];

            if (string.IsNullOrEmpty(password))
            {
                return;
            }

            if (await userManager.FindByNameAsync(Users[0].UserName) != null)
            {
                return;
            }

            var userIds = new Dictionary<string, string>();

            foreach (var demoUser in Users)
            {
                var user = new ApplicationUser
                {
                    UserName = demoUser.UserName,
                    Email = demoUser.Email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Demo user {demoUser.UserName} was not created: {errors}");
                }

                await userManager.AddToRoleAsync(user, RoleConstants.User);
                userIds[demoUser.UserName] = user.Id;
            }

            var catalog = await context.CatalogItems.ToDictionaryAsync(c => c.ServiceType);

            foreach (var demoOrder in Orders)
            {
                var item = catalog[demoOrder.Type];
                var createdOn = DateTime.Now.AddDays(-demoOrder.DaysAgo);

                var order = new Service
                {
                    ServiceType = demoOrder.Type,
                    Tier = demoOrder.Tier,
                    Status = demoOrder.Status,
                    Title = item.Title,
                    Description = demoOrder.Description,
                    Price = ServicePricing.CalculatePrice(item.BasePrice, demoOrder.Tier),
                    CreatedOn = createdOn,
                    UserId = userIds[demoOrder.UserName]
                };

                if (demoOrder.Rating.HasValue && demoOrder.Comment != null)
                {
                    order.Review = new Review
                    {
                        Rating = demoOrder.Rating.Value,
                        Comment = demoOrder.Comment,
                        CreatedOn = createdOn.AddDays(3)
                    };
                }

                context.Services.Add(order);
            }

            await context.SaveChangesAsync();
        }
    }
}
