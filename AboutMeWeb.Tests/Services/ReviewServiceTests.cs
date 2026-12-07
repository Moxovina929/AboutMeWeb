using AboutMeWeb.Data;
using AboutMeWeb.Models;
using AboutMeWeb.Services;

namespace AboutMeWeb.Tests.Services
{
    [TestFixture]
    public class ReviewServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ReviewService _service = null!;

        [SetUp]
        public void SetUp()
        {
            _context = TestDb.Create();
            _service = new ReviewService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Dispose();
        }

        [Test]
        public async Task CreateAsync_AddsReview()
        {
            var order = TestDb.AddOrder(_context, null);

            await _service.CreateAsync(new Review
            {
                ServiceId = order.Id,
                Rating = 5,
                Comment = "Everything works great",
                CreatedOn = DateTime.Now
            });

            Assert.That(_context.Reviews.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetLatestAsync_ReturnsNewestReviews()
        {
            var old = TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 4, "Old review text");
            old.CreatedOn = DateTime.Now.AddDays(-10);
            _context.SaveChanges();

            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 5, "Second review");
            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 3, "Third review");

            var latest = await _service.GetLatestAsync(2);

            Assert.That(latest, Has.Count.EqualTo(2));
            Assert.That(latest.Select(r => r.Comment), Does.Not.Contain("Old review text"));
            Assert.That(latest.First().Service, Is.Not.Null);
        }

        [Test]
        public async Task GetPagedAsync_FiltersByRating()
        {
            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 5);
            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 5);
            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 3);

            var fiveStars = await _service.GetPagedAsync(null, 5, 1, 10);
            var all = await _service.GetPagedAsync(null, null, 1, 10);

            Assert.That(fiveStars.TotalCount, Is.EqualTo(2));
            Assert.That(all.TotalCount, Is.EqualTo(3));
        }

        [Test]
        public async Task GetPagedAsync_SearchesInCommentAndUserName()
        {
            var maria = TestDb.AddUser(_context, "maria");
            TestDb.AddReview(_context, TestDb.AddOrder(_context, maria.Id).Id, 4, "Nice landing page");
            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 5, "The server is fast");

            var byComment = await _service.GetPagedAsync("server", null, 1, 10);
            var byUser = await _service.GetPagedAsync("maria", null, 1, 10);

            Assert.That(byComment.TotalCount, Is.EqualTo(1));
            Assert.That(byComment.Items[0].Comment, Is.EqualTo("The server is fast"));
            Assert.That(byUser.TotalCount, Is.EqualTo(1));
        }

        [Test]
        public async Task GetPagedAsync_ReturnsPage()
        {
            for (int i = 0; i < 8; i++)
            {
                TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 4);
            }

            var secondPage = await _service.GetPagedAsync(null, null, 2, 6);

            Assert.That(secondPage.Items, Has.Count.EqualTo(2));
            Assert.That(secondPage.PageIndex, Is.EqualTo(2));
        }

        [Test]
        public async Task GetUserReviewAsync_ReturnsReviewOnlyForOwner()
        {
            var owner = TestDb.AddUser(_context, "owner");
            var stranger = TestDb.AddUser(_context, "stranger");
            var review = TestDb.AddReview(_context, TestDb.AddOrder(_context, owner.Id).Id, 5);

            var forOwner = await _service.GetUserReviewAsync(review.Id, owner.Id);
            var forStranger = await _service.GetUserReviewAsync(review.Id, stranger.Id);

            Assert.That(forOwner, Is.Not.Null);
            Assert.That(forStranger, Is.Null);
        }

        [Test]
        public async Task UpdateAsync_ChangesRatingAndComment()
        {
            var review = TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 2, "Not good");

            await _service.UpdateAsync(review.Id, 4, "Better after the fix");

            var updated = _context.Reviews.Find(review.Id)!;
            Assert.That(updated.Rating, Is.EqualTo(4));
            Assert.That(updated.Comment, Is.EqualTo("Better after the fix"));
        }

        [Test]
        public void UpdateAsync_DoesNothing_WhenReviewDoesNotExist()
        {
            Assert.DoesNotThrowAsync(() => _service.UpdateAsync(999, 5, "Some comment"));
        }

        [Test]
        public async Task DeleteAsync_RemovesReview()
        {
            var review = TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 5);

            await _service.DeleteAsync(review.Id);

            Assert.That(_context.Reviews.Count(), Is.EqualTo(0));
        }

        [Test]
        public void DeleteAsync_DoesNothing_WhenReviewDoesNotExist()
        {
            Assert.DoesNotThrowAsync(() => _service.DeleteAsync(999));
        }

        [Test]
        public async Task GetAverageRatingAsync_ReturnsAverage()
        {
            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 5);
            TestDb.AddReview(_context, TestDb.AddOrder(_context, null).Id, 4);

            var average = await _service.GetAverageRatingAsync();

            Assert.That(average, Is.EqualTo(4.5));
            Assert.That(await _service.GetCountAsync(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetAverageRatingAsync_ReturnsZero_WhenThereAreNoReviews()
        {
            var average = await _service.GetAverageRatingAsync();

            Assert.That(average, Is.EqualTo(0));
        }
    }
}
