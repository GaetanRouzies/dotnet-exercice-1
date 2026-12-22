using System.ComponentModel.DataAnnotations;

namespace StreamingApi.Dtos;

public class MovieListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ReleaseYear { get; set; }
    public int DurationMinutes { get; set; }
    public int ReviewCount { get; set; }
}

public class MovieDetails
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ReleaseYear { get; set; }
    public int DurationMinutes { get; set; }
    public List<string> Genres { get; set; } = [];
}

public class MovieRankingItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ReviewCount { get; set; }
    public double? AverageScore { get; set; }
}

public class CreateMovieRequest
{
    [Required, StringLength(200)]
    public string Title { get; set; } = "";

    [Range(1900, 2100)]
    public int ReleaseYear { get; set; }

    [Range(1, 600)]
    public int DurationMinutes { get; set; }

    public List<int> GenreIds { get; set; } = [];
}

public class UpdateDurationRequest
{
    [Range(1, 600)]
    public int DurationMinutes { get; set; }
}
