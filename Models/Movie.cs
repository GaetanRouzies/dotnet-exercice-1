namespace StreamingApi.Models;

public class Movie
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int ReleaseYear { get; set; }
    public int DurationMinutes { get; set; }
    public List<Genre> Genres { get; set; } = [];
    public List<MovieReview> Reviews { get; set; } = [];
}
