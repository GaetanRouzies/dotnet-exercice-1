namespace StreamingApi.Dtos;

public class TvShowDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ReleaseYear { get; set; }
    public int Seasons { get; set; }
    public int ReviewCount { get; set; }
}

public class TvShowRankingItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ReviewCount { get; set; }
    public double? AverageScore { get; set; }
}

public class UpdateSeasonsRequest
{
    public int Seasons { get; set; }
}
