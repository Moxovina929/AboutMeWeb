namespace AboutMeWeb.ViewModels
{
    public class PagerViewModel
    {
        public int PageIndex { get; set; }

        public int TotalPages { get; set; }

        public Dictionary<string, string> RouteValues { get; set; } = new();
    }
}
