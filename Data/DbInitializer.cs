using StreamingApi.Models;

namespace StreamingApi.Data;

public static class DbInitializer
{
    public static void Reset(StreamingContext context)
    {
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var drama = new Genre { Name = "Drame" };
        var crime = new Genre { Name = "Policier" };
        var sciFi = new Genre { Name = "Science-fiction" };
        var comedy = new Genre { Name = "Comédie" };

        context.Movies.AddRange(
            Movie("Le Dernier Phare", 2017, 112, [drama], 5, 4),
            Movie("Orbite 9", 2021, 128, [sciFi], 4, 4, 5),
            Movie("L'Affaire Vidal", 2019, 98, [crime, drama], 3),
            Movie("Dimanche en famille", 2023, 91, [comedy]));

        context.TvShows.AddRange(
            TvShow("Les Ombres du Port", 2012, 4, [drama, crime], 5, 4, 5, 4),
            TvShow("Code Rouge", 2016, 3, [crime], 4, 3, 4),
            TvShow("L'Heure bleue", 2018, 2, [drama], 5, 5, 4),
            TvShow("Station Zéro", 2021, 2, [sciFi], 2, 3),
            TvShow("Hors Ligne", 2023, 1, [comedy]));

        context.SaveChanges();
    }

    private static Movie Movie(string title, int year, int duration, List<Genre> genres, params int[] scores) => new()
    {
        Title = title,
        ReleaseYear = year,
        DurationMinutes = duration,
        Genres = genres,
        Reviews = scores.Select(score => new MovieReview { Score = score }).ToList()
    };

    private static TvShow TvShow(string title, int year, int seasons, List<Genre> genres, params int[] scores) => new()
    {
        Title = title,
        ReleaseYear = year,
        Seasons = seasons,
        Genres = genres,
        Reviews = scores.Select(score => new TvShowReview { Score = score }).ToList()
    };
}
