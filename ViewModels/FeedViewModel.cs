namespace Kindo.ViewModels
{
    public class FeedViewModel
    {
        public List<KindoViewModel> Kindos { get; set; } = new List<KindoViewModel>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public string? CurrentTagFilter { get; set; }
        public string? CurrentCityFilter { get; set; }
        public string? CurrentCountryFilter { get; set; }
        public string? CurrentUserNameFilter { get; set; }
        public bool IsFollowingFeed { get; set; } = false;
    }
}
