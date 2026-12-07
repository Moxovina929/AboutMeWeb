using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AboutMeWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddCheckConstraint(
                name: "CK_Services_Price",
                table: "Services",
                sql: "[Price] >= 0 AND [Price] <= 10000");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reviews_Rating",
                table: "Reviews",
                sql: "[Rating] BETWEEN 1 AND 5");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CatalogItems_BasePrice",
                table: "CatalogItems",
                sql: "[BasePrice] >= 1 AND [BasePrice] <= 5000");

            migrationBuilder.AddCheckConstraint(
                name: "CK_BioEntries_Year",
                table: "BioEntries",
                sql: "[Year] BETWEEN 2000 AND 2100");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Services_Price",
                table: "Services");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Reviews_Rating",
                table: "Reviews");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CatalogItems_BasePrice",
                table: "CatalogItems");

            migrationBuilder.DropCheckConstraint(
                name: "CK_BioEntries_Year",
                table: "BioEntries");
        }
    }
}
