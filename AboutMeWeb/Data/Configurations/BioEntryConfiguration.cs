using AboutMeWeb.Common;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AboutMeWeb.Data.Configurations
{
    public class BioEntryConfiguration : IEntityTypeConfiguration<BioEntry>
    {
        public void Configure(EntityTypeBuilder<BioEntry> builder)
        {
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_BioEntries_Year",
                $"[Year] BETWEEN {ValidationConstants.BioYearMinValue} AND {ValidationConstants.BioYearMaxValue}"));

            builder.HasData(
                new BioEntry
                {
                    Id = 1,
                    Year = 2018,
                    Title = "First steps",
                    Text = "I started playing Garry's Mod and became interested in how to create your own server. I wanted to understand the mechanics and create my own content.",
                    Image = "gmod.png"
                },
                new BioEntry
                {
                    Id = 2,
                    Year = 2021,
                    Title = "Minecraft servers",
                    Text = "I set up my first Minecraft server for friends, learned how to install plugins and mods and hosting services.",
                    Image = "minecraft.png"
                },
                new BioEntry
                {
                    Id = 3,
                    Year = 2024,
                    Title = "Programming",
                    Text = "I started learning C# and object-oriented programming. My first console applications and small games.",
                    Image = "software.png"
                },
                new BioEntry
                {
                    Id = 4,
                    Year = 2025,
                    Title = "AI Integration",
                    Text = "I helped my friends to make AI-powered applications.",
                    Image = "ai.png"
                },
                new BioEntry
                {
                    Id = 5,
                    Year = 2026,
                    Title = "Web development",
                    Text = "Now I am learning ASP.NET Core. This website is my course project.",
                    Image = "website.png"
                });
        }
    }
}
