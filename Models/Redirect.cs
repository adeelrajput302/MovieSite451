namespace MovieSite.Models
{
    public class Redirect
    {
        public int Id { get; set; }
        public string OriginalPath { get; set; } // e.g., "/download/1"
        public string TargetUrl { get; set; } // e.g., "https://affiliate.com/download"
    }
}
