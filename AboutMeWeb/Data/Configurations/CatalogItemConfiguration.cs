using AboutMeWeb.Common;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AboutMeWeb.Data.Configurations
{
    public class CatalogItemConfiguration : IEntityTypeConfiguration<CatalogItem>
    {
        public void Configure(EntityTypeBuilder<CatalogItem> builder)
        {
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_CatalogItems_BasePrice",
                $"[BasePrice] >= {ValidationConstants.CatalogPriceMinValue} AND [BasePrice] <= {ValidationConstants.CatalogPriceMaxValue}"));

            builder
                .HasIndex(c => c.ServiceType)
                .IsUnique();

            builder.HasData(
                new CatalogItem
                {
                    Id = 1,
                    ServiceType = ServiceType.GmodServer,
                    Title = "GMod server creation",
                    Description = "Garry's Mod server setup, configuration and custom gamemode development.",
                    BasePrice = 100m,
                    Icon = "🎮",
                    Image = "gmod.png"
                },
                new CatalogItem
                {
                    Id = 2,
                    ServiceType = ServiceType.MinecraftServer,
                    Title = "Minecraft server creation",
                    Description = "Minecraft server setup, plugins, mods and configuration.",
                    BasePrice = 80m,
                    Icon = "🧱",
                    Image = "minecraft.png"
                },
                new CatalogItem
                {
                    Id = 3,
                    ServiceType = ServiceType.Website,
                    Title = "Website creation",
                    Description = "Responsive websites with custom design and functionality.",
                    BasePrice = 150m,
                    Icon = "🌐",
                    Image = "website.png"
                },
                new CatalogItem
                {
                    Id = 4,
                    ServiceType = ServiceType.AiAgentIntegration,
                    Title = "AI agent integration",
                    Description = "AI agent integration into applications and existing workflows.",
                    BasePrice = 120m,
                    Icon = "🤖",
                    Image = "ai.png"
                },
                new CatalogItem
                {
                    Id = 5,
                    ServiceType = ServiceType.CustomApplication,
                    Title = "Custom application development",
                    Description = "Custom application development tailored to your requirements.",
                    BasePrice = 200m,
                    Icon = "💻",
                    Image = "software.png"
                });
        }
    }
}
