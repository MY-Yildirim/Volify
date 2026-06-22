namespace Volify.Models
{
    public class Song
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Artist { get; set; }

        public string? ImageUrl { get; set; }

        public string? SoundCloudUrl { get; set; }
    }
}