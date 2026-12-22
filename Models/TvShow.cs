namespace StreamingApi.Models;

public class TvShow
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int ReleaseYear { get; set; }
    public int Seasons { get; set; }
    public List<Genre> Genres { get; set; } = [];
    public List<TvShowReview> Reviews { get; set; } = [];
}
