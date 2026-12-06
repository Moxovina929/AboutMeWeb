using AboutMeWeb.Common;
using AboutMeWeb.Data;

namespace AboutMeWeb.Tests.Common
{
    [TestFixture]
    public class PaginatedListTests
    {
        private ApplicationDbContext _context = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDb.Create();

            for (int i = 0; i < 12; i++)
            {
                TestDb.AddOrder(_context, null);
            }
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateAsync_CalculatesPages()
        {
            var page = await PaginatedList<AboutMeWeb.Models.Service>.CreateAsync(_context.Services.OrderBy(s => s.Id), 2, 5);

            Assert.That(page.TotalCount, Is.EqualTo(12));
            Assert.That(page.TotalPages, Is.EqualTo(3));
            Assert.That(page.Items, Has.Count.EqualTo(5));
            Assert.That(page.HasPreviousPage, Is.True);
            Assert.That(page.HasNextPage, Is.True);
        }

        [TestCase(-3, 1)]
        [TestCase(0, 1)]
        [TestCase(100, 3)]
        public async Task CreateAsync_FixesWrongPageNumber(int requestedPage, int expectedPage)
        {
            var page = await PaginatedList<AboutMeWeb.Models.Service>.CreateAsync(_context.Services.OrderBy(s => s.Id), requestedPage, 5);

            Assert.That(page.PageIndex, Is.EqualTo(expectedPage));
        }

        [Test]
        public async Task CreateAsync_ReturnsOneEmptyPage_WhenThereIsNoData()
        {
            var page = await PaginatedList<AboutMeWeb.Models.Review>.CreateAsync(_context.Reviews.OrderBy(r => r.Id), 1, 5);

            Assert.That(page.Items, Is.Empty);
            Assert.That(page.TotalPages, Is.EqualTo(1));
            Assert.That(page.HasNextPage, Is.False);
            Assert.That(page.HasPreviousPage, Is.False);
        }
    }
}
