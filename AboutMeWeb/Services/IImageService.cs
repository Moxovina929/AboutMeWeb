namespace AboutMeWeb.Services
{
    public interface IImageService
    {
        List<string> GetSiteImages();
        bool Exists(string fileName);
    }
}
