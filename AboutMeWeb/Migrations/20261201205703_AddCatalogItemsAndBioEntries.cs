using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AboutMeWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogItemsAndBioEntries : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BioEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BioEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CatalogItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceType = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    BasePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Icon = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatalogItems", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "BioEntries",
                columns: new[] { "Id", "Image", "Text", "Title", "Year" },
                values: new object[,]
                {
                    { 1, "gmod.png", "I started playing Garry's Mod and became interested in how to create your own server. I wanted to understand the mechanics and create my own content.", "First steps", 2018 },
                    { 2, "minecraft.png", "I set up my first Minecraft server for friends, learned how to install plugins and mods and hosting services.", "Minecraft servers", 2021 },
                    { 3, "software.png", "I started learning C# and object-oriented programming. My first console applications and small games.", "Programming", 2024 },
                    { 4, "ai.png", "I helped my friends to make AI-powered applications.", "AI Integration", 2025 },
                    { 5, "website.png", "Now I am learning ASP.NET Core. This website is my course project.", "Web development", 2026 }
                });

            migrationBuilder.InsertData(
                table: "CatalogItems",
                columns: new[] { "Id", "BasePrice", "Description", "Icon", "Image", "ServiceType", "Title" },
                values: new object[,]
                {
                    { 1, 100m, "Garry's Mod server setup, configuration and custom gamemode development.", "🎮", "gmod.png", 0, "GMod server creation" },
                    { 2, 80m, "Minecraft server setup, plugins, mods and configuration.", "🧱", "minecraft.png", 1, "Minecraft server creation" },
                    { 3, 150m, "Responsive websites with custom design and functionality.", "🌐", "website.png", 2, "Website creation" },
                    { 4, 120m, "AI agent integration into applications and existing workflows.", "🤖", "ai.png", 3, "AI agent integration" },
                    { 5, 200m, "Custom application development tailored to your requirements.", "💻", "software.png", 4, "Custom application development" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CatalogItems_ServiceType",
                table: "CatalogItems",
                column: "ServiceType",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BioEntries");

            migrationBuilder.DropTable(
                name: "CatalogItems");
        }
    }
}
