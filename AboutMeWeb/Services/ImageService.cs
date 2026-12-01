namespace AboutMeWeb.Services
{
    public class ImageService : IImageService
    {
        private static readonly string[] AllowedExtensions = { ".png", ".jpg", ".jpeg", ".webp" };

        private readonly string _imagesFolder;

        public ImageService(IWebHostEnvironment environment)
        {
            _imagesFolder = Path.Combine(environment.WebRootPath, "img");
        }

        public List<string> GetSiteImages()
        {
            if (!Directory.Exists(_imagesFolder))
            {
                return new List<string>();
            }

            return Directory.GetFiles(_imagesFolder)
                .Where(f => AllowedExtensions.Contains(Path.GetExtension(f).ToLower()))
                .Select(f => Path.GetFileName(f))
                .OrderBy(f => f)
                .ToList();
        }

        public bool Exists(string fileName)
        {
            return GetSiteImages().Contains(fileName);
        }
    }
}
