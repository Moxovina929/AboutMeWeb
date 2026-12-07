using AboutMeWeb.Common;
using AboutMeWeb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AboutMeWeb.Data.Configurations
{
    public class ServiceConfiguration : IEntityTypeConfiguration<Service>
    {
        public void Configure(EntityTypeBuilder<Service> builder)
        {
            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Services_Price",
                $"[Price] >= {ValidationConstants.ServicePriceMinValue} AND [Price] <= {ValidationConstants.ServicePriceMaxValue}"));

            builder
                .Property(s => s.CreatedOn)
                .HasDefaultValueSql("GETDATE()");

            builder
                .HasOne(s => s.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
