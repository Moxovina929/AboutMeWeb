namespace AboutMeWeb.Common
{
    public static class ValidationConstants
    {
        // Service
        public const int ServiceTitleMinLength = 3;
        public const int ServiceTitleMaxLength = 80;
        public const int ServiceDescriptionMinLength = 10;
        public const int ServiceDescriptionMaxLength = 1000;
        public const int ServicePriceMinValue = 0;
        public const int ServicePriceMaxValue = 10000;

        // Review
        public const int ReviewRatingMinValue = 1;
        public const int ReviewRatingMaxValue = 5;
        public const int ReviewCommentMinLength = 5;
        public const int ReviewCommentMaxLength = 500;

        // Catalog item
        public const int CatalogTitleMinLength = 3;
        public const int CatalogTitleMaxLength = 80;
        public const int CatalogDescriptionMinLength = 10;
        public const int CatalogDescriptionMaxLength = 300;
        public const int CatalogIconMaxLength = 10;
        public const double CatalogPriceMinValue = 1;
        public const double CatalogPriceMaxValue = 5000;

        // Bio entry
        public const int BioYearMinValue = 2000;
        public const int BioYearMaxValue = 2100;
        public const int BioTitleMinLength = 3;
        public const int BioTitleMaxLength = 60;
        public const int BioTextMinLength = 10;
        public const int BioTextMaxLength = 500;

        // Images from wwwroot/img
        public const int ImageNameMaxLength = 100;
        public const string ImageNameRegex = @"^[a-zA-Z0-9_\-]+\.(png|jpg|jpeg|webp)$";

        // User
        public const int UserNameMinLength = 3;
        public const int UserNameMaxLength = 20;
    }
}
