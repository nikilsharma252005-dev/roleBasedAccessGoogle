namespace roleBasedAccessGoogle.Models
{
    public class DashboardModel
    {
        public string Role { get; set; } = "";
        public string TinyUrl { get; set; } = ""; // now stores FullUrl from DB
    }
}
