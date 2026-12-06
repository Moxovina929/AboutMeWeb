using AboutMeWeb.Data;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;
using AboutMeWeb.Services;

namespace AboutMeWeb.Tests.Services
{
    [TestFixture]
    public class CatalogItemServiceTests
    {
        private ApplicationDbContext _context = null!;
        private CatalogItemService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDb.Create();
            _service = new CatalogItemService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllAsync_ReturnsSeededCatalog()
        {
            var items = await _service.GetAllAsync();

            Assert.That(items, Has.Count.EqualTo(5));
            Assert.That(items.First().ServiceType, Is.EqualTo(ServiceType.GmodServer));
        }

        [Test]
        public async Task GetByIdAsync_ReturnsItem_OrNull()
        {
            var existing = await _service.GetByIdAsync(1);
            var missing = await _service.GetByIdAsync(999);

            Assert.That(existing, Is.Not.Null);
            Assert.That(missing, Is.Null);
        }

        [Test]
        public async Task GetByTypeAsync_ReturnsItemOfThisType()
        {
            var item = await _service.GetByTypeAsync(ServiceType.MinecraftServer);

            Assert.That(item, Is.Not.Null);
            Assert.That(item!.Title, Is.EqualTo("Minecraft server creation"));
        }

        [Test]
        public async Task UpdateAsync_ChangesFields_ButNotServiceType()
        {
            var result = await _service.UpdateAsync(new CatalogItem
            {
                Id = 2,
                ServiceType = ServiceType.Website,
                Title = "Minecraft server",
                Description = "New description for minecraft",
                BasePrice = 90m,
                Icon = "⛏",
                Image = "minecraft.png"
            });

            var item = _context.CatalogItems.Find(2)!;

            Assert.That(result, Is.True);
            Assert.That(item.Title, Is.EqualTo("Minecraft server"));
            Assert.That(item.BasePrice, Is.EqualTo(90m));
            Assert.That(item.ServiceType, Is.EqualTo(ServiceType.MinecraftServer));
        }

        [Test]
        public async Task UpdateAsync_ReturnsFalse_WhenItemDoesNotExist()
        {
            var result = await _service.UpdateAsync(new CatalogItem { Id = 999 });

            Assert.That(result, Is.False);
        }
    }
}
