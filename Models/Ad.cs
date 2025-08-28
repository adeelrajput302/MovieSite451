namespace MovieSite.Models
{
    public class Ad
    {
        public int Id { get; set; }
        public string Type { get; set; } // e.g., "popup", "sidebar", "redirect"
        public string Content { get; set; } // HTML content or image path
        public string Url { get; set; } // Optional link
    }
}
