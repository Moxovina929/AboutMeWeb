namespace AboutMeWeb.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int OrdersCount { get; set; }

        public int PendingOrdersCount { get; set; }

        public int InProgressOrdersCount { get; set; }

        public int ReviewsCount { get; set; }

        public double AverageRating { get; set; }
    }
}
