using AboutMeWeb.Enums;
using AboutMeWeb.Services;

namespace AboutMeWeb.Tests.Services
{
    [TestFixture]
    public class ServicePricingTests
    {
        [TestCase(ServiceTier.Basic, 1.0)]
        [TestCase(ServiceTier.Advanced, 1.5)]
        [TestCase(ServiceTier.Hard, 2.0)]
        public void GetMultiplier_ReturnsCorrectValue(ServiceTier tier, double expected)
        {
            Assert.That(ServicePricing.GetMultiplier(tier), Is.EqualTo((decimal)expected));
        }

        [Test]
        public void GetMultiplier_Throws_ForUnknownTier()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => ServicePricing.GetMultiplier((ServiceTier)99));
        }

        [TestCase(100, ServiceTier.Basic, 100)]
        [TestCase(80, ServiceTier.Advanced, 120)]
        [TestCase(150, ServiceTier.Hard, 300)]
        [TestCase(33.33, ServiceTier.Advanced, 50)]
        public void CalculatePrice_MultipliesAndRounds(double basePrice, ServiceTier tier, double expected)
        {
            var price = ServicePricing.CalculatePrice((decimal)basePrice, tier);

            Assert.That(price, Is.EqualTo((decimal)expected));
        }
    }
}
