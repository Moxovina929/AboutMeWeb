using AboutMeWeb.Data;
using AboutMeWeb.Models;
using AboutMeWeb.Services;

namespace AboutMeWeb.Tests.Services
{
    [TestFixture]
    public class BioServiceTests
    {
        private ApplicationDbContext _context = null!;
        private BioService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDb.Create();
            _service = new BioService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task GetAllAsync_ReturnsEntriesSortedByYear()
        {
            await _service.CreateAsync(new BioEntry
            {
                Year = 2010,
                Title = "School",
                Text = "My first computer at school.",
                Image = "logo.png"
            });

            var entries = await _service.GetAllAsync();

            Assert.That(entries, Has.Count.EqualTo(6));
            Assert.That(entries.First().Year, Is.EqualTo(2010));
            Assert.That(entries.Select(e => e.Year), Is.Ordered);
        }

        [Test]
        public async Task GetByIdAsync_ReturnsEntry_OrNull()
        {
            Assert.That(await _service.GetByIdAsync(1), Is.Not.Null);
            Assert.That(await _service.GetByIdAsync(999), Is.Null);
        }

        [Test]
        public async Task UpdateAsync_ChangesEntry()
        {
            var result = await _service.UpdateAsync(new BioEntry
            {
                Id = 1,
                Year = 2019,
                Title = "Changed title",
                Text = "Changed text of the entry.",
                Image = "gmod.png"
            });

            var entry = _context.BioEntries.Find(1)!;

            Assert.That(result, Is.True);
            Assert.That(entry.Year, Is.EqualTo(2019));
            Assert.That(entry.Title, Is.EqualTo("Changed title"));
        }

        [Test]
        public async Task UpdateAsync_ReturnsFalse_WhenEntryDoesNotExist()
        {
            var result = await _service.UpdateAsync(new BioEntry { Id = 999 });

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteAsync_RemovesEntry()
        {
            var result = await _service.DeleteAsync(1);

            Assert.That(result, Is.True);
            Assert.That(_context.BioEntries.Count(), Is.EqualTo(4));
        }

        [Test]
        public async Task DeleteAsync_ReturnsFalse_WhenEntryDoesNotExist()
        {
            var result = await _service.DeleteAsync(999);

            Assert.That(result, Is.False);
        }
    }
}
