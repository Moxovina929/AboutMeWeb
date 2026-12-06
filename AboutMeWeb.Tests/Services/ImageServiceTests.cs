using AboutMeWeb.Services;
using Microsoft.AspNetCore.Hosting;
using Moq;

namespace AboutMeWeb.Tests.Services
{
    [TestFixture]
    public class ImageServiceTests
    {
        private string _webRoot = null!;

        [SetUp]
        public void SetUp()
        {
            _webRoot = Path.Combine(Path.GetTempPath(), "AboutMeWebTests", Guid.NewGuid().ToString());
            Directory.CreateDirectory(Path.Combine(_webRoot, "img"));

            File.WriteAllText(Path.Combine(_webRoot, "img", "b.png"), "");
            File.WriteAllText(Path.Combine(_webRoot, "img", "a.jpg"), "");
            File.WriteAllText(Path.Combine(_webRoot, "img", "notes.txt"), "");
        }

        [TearDown]
        public void TearDown()
        {
            Directory.Delete(_webRoot, true);
        }

        private ImageService CreateService(string webRoot)
        {
            var environment = new Mock<IWebHostEnvironment>();
            environment.Setup(e => e.WebRootPath).Returns(webRoot);

            return new ImageService(environment.Object);
        }

        [Test]
        public void GetSiteImages_ReturnsOnlyImagesSortedByName()
        {
            var images = CreateService(_webRoot).GetSiteImages();

            Assert.That(images, Is.EqualTo(new[] { "a.jpg", "b.png" }));
        }

        [Test]
        public void Exists_ChecksFileName()
        {
            var service = CreateService(_webRoot);

            Assert.That(service.Exists("b.png"), Is.True);
            Assert.That(service.Exists("notes.txt"), Is.False);
            Assert.That(service.Exists("../appsettings.json"), Is.False);
        }

        [Test]
        public void GetSiteImages_ReturnsEmptyList_WhenFolderDoesNotExist()
        {
            var images = CreateService(Path.Combine(_webRoot, "missing")).GetSiteImages();

            Assert.That(images, Is.Empty);
        }
    }
}
