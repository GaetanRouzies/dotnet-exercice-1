namespace StreamingApi.Models;

public class MovieReview
{
    public int Id { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }
    public int MovieId { get; set; }
}

public class TvShowReview
{
    public int Id { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }
    public int TvShowId { get; set; }
}
