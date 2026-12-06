using AboutMeWeb.Data;
using AboutMeWeb.Enums;
using AboutMeWeb.Models;
using AboutMeWeb.Services;

namespace AboutMeWeb.Tests.Services
{
    [TestFixture]
    public class ServiceCatalogServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ServiceCatalogService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDb.Create();
            _service = new ServiceCatalogService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateAsync_AddsOrderToDatabase()
        {
            var order = new Service
            {
                Title = "Website creation",
                Description = "My new website",
                Price = 150m,
                ServiceType = ServiceType.Website,
                Tier = ServiceTier.Basic
            };

            await _service.CreateAsync(order);

            Assert.That(_context.Services.Count(), Is.EqualTo(1));
            Assert.That(order.Id, Is.GreaterThan(0));
            Assert.That(order.Status, Is.EqualTo(OrderStatus.Pending));
        }

        [Test]
        public async Task GetPagedAsync_WithoutFilters_ReturnsNewestFirst()
        {
            TestDb.AddOrder(_context, null, title: "Old order", daysAgo: 10);
            TestDb.AddOrder(_context, null, title: "New order", daysAgo: 1);

            var result = await _service.GetPagedAsync(null, null, null, 1, 10);

            Assert.That(result.TotalCount, Is.EqualTo(2));
            Assert.That(result.Items.First().Title, Is.EqualTo("New order"));
        }

        [Test]
        public async Task GetPagedAsync_SplitsResultIntoPages()
        {
            for (int i = 0; i < 7; i++)
            {
                TestDb.AddOrder(_context, null, daysAgo: i);
            }

            var firstPage = await _service.GetPagedAsync(null, null, null, 1, 5);
            var secondPage = await _service.GetPagedAsync(null, null, null, 2, 5);

            Assert.That(firstPage.Items, Has.Count.EqualTo(5));
            Assert.That(secondPage.Items, Has.Count.EqualTo(2));
            Assert.That(firstPage.TotalPages, Is.EqualTo(2));
            Assert.That(firstPage.HasNextPage, Is.True);
            Assert.That(secondPage.HasNextPage, Is.False);
        }

        [Test]
        public async Task GetPagedAsync_FiltersByTypeAndStatus()
        {
            TestDb.AddOrder(_context, null, ServiceType.GmodServer, OrderStatus.Completed);
            TestDb.AddOrder(_context, null, ServiceType.GmodServer, OrderStatus.Pending);
            TestDb.AddOrder(_context, null, ServiceType.Website, OrderStatus.Completed);

            var byType = await _service.GetPagedAsync(null, ServiceType.GmodServer, null, 1, 10);
            var byTypeAndStatus = await _service.GetPagedAsync(null, ServiceType.GmodServer, OrderStatus.Completed, 1, 10);

            Assert.That(byType.TotalCount, Is.EqualTo(2));
            Assert.That(byTypeAndStatus.TotalCount, Is.EqualTo(1));
        }

        [Test]
        public async Task GetPagedAsync_SearchesInDescriptionAndUserName()
        {
            var maria = TestDb.AddUser(_context, "maria");
            TestDb.AddOrder(_context, maria.Id, description: "Landing page for a bakery");
            TestDb.AddOrder(_context, null, description: "Minecraft survival server");

            var byUser = await _service.GetPagedAsync("maria", null, null, 1, 10);
            var byText = await _service.GetPagedAsync("survival", null, null, 1, 10);
            var nothing = await _service.GetPagedAsync("something else", null, null, 1, 10);

            Assert.That(byUser.TotalCount, Is.EqualTo(1));
            Assert.That(byText.TotalCount, Is.EqualTo(1));
            Assert.That(nothing.TotalCount, Is.EqualTo(0));
        }

        [Test]
        public async Task GetUserOrdersAsync_ReturnsOnlyOrdersOfThisUser()
        {
            var alex = TestDb.AddUser(_context, "alex");
            var john = TestDb.AddUser(_context, "john");
            TestDb.AddOrder(_context, alex.Id);
            TestDb.AddOrder(_context, alex.Id);
            TestDb.AddOrder(_context, john.Id);

            var orders = await _service.GetUserOrdersAsync(alex.Id);

            Assert.That(orders, Has.Count.EqualTo(2));
            Assert.That(orders.All(o => o.UserId == alex.Id), Is.True);
        }

        [Test]
        public async Task GetUserOrderAsync_ReturnsNull_ForOrderOfAnotherUser()
        {
            var alex = TestDb.AddUser(_context, "alex");
            var john = TestDb.AddUser(_context, "john");
            var order = TestDb.AddOrder(_context, john.Id);

            var ownOrder = await _service.GetUserOrderAsync(order.Id, john.Id);
            var foreignOrder = await _service.GetUserOrderAsync(order.Id, alex.Id);

            Assert.That(ownOrder, Is.Not.Null);
            Assert.That(foreignOrder, Is.Null);
        }

        [Test]
        public async Task GetCountAsync_And_GetCountByStatusAsync_CountCorrectly()
        {
            TestDb.AddOrder(_context, null, status: OrderStatus.Pending);
            TestDb.AddOrder(_context, null, status: OrderStatus.Pending);
            TestDb.AddOrder(_context, null, status: OrderStatus.Completed);

            Assert.That(await _service.GetCountAsync(), Is.EqualTo(3));
            Assert.That(await _service.GetCountByStatusAsync(OrderStatus.Pending), Is.EqualTo(2));
            Assert.That(await _service.GetCountByStatusAsync(OrderStatus.Cancelled), Is.EqualTo(0));
        }

        [Test]
        public async Task ChangeStatusAsync_UpdatesStatus()
        {
            var order = TestDb.AddOrder(_context, null);

            var result = await _service.ChangeStatusAsync(order.Id, OrderStatus.InProgress);

            Assert.That(result, Is.True);
            Assert.That(_context.Services.Find(order.Id)!.Status, Is.EqualTo(OrderStatus.InProgress));
        }

        [Test]
        public async Task ChangeStatusAsync_ReturnsFalse_WhenOrderDoesNotExist()
        {
            var result = await _service.ChangeStatusAsync(999, OrderStatus.Completed);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteAsync_RemovesOrder()
        {
            var order = TestDb.AddOrder(_context, null);

            var result = await _service.DeleteAsync(order.Id);

            Assert.That(result, Is.True);
            Assert.That(_context.Services.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task DeleteAsync_ReturnsFalse_WhenOrderDoesNotExist()
        {
            var result = await _service.DeleteAsync(999);

            Assert.That(result, Is.False);
        }
    }
}
