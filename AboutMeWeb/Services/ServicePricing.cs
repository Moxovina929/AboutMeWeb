using AboutMeWeb.Enums;

namespace AboutMeWeb.Services
{
    public static class ServicePricing
    {
        public static decimal GetMultiplier(ServiceTier tier)
        {
            return tier switch
            {
                ServiceTier.Basic => 1.0m,
                ServiceTier.Advanced => 1.5m,
                ServiceTier.Hard => 2.0m,

                _ => throw new ArgumentOutOfRangeException(
                    nameof(tier),
                    "Unknown service tier.")
            };
        }

        public static decimal CalculatePrice(decimal basePrice, ServiceTier tier)
        {
            return Math.Round(basePrice * GetMultiplier(tier), 2);
        }
    }
}
