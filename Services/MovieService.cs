using Microsoft.EntityFrameworkCore;
using StreamingApi.Data;
using StreamingApi.Dtos;
using StreamingApi.Models;

namespace StreamingApi.Services;

/// <summary>Lecture et écriture des films avec EF Core.</summary>
public class MovieService(StreamingContext context)
{
    public Task<List<MovieListItem>> GetAllAsync() =>
        context.Movies
            .OrderBy(movie => movie.Title)
            .Select(movie => new MovieListItem
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                DurationMinutes = movie.DurationMinutes,
                ReviewCount = movie.Reviews.Count
            })
            .ToListAsync();

    public Task<MovieDetails?> GetByIdAsync(int id) =>
        context.Movies
            .Where(movie => movie.Id == id)
            .Select(movie => new MovieDetails
            {
                Id = movie.Id,
                Title = movie.Title,
                ReleaseYear = movie.ReleaseYear,
                DurationMinutes = movie.DurationMinutes,
                Genres = movie.Genres.Select(genre => genre.Name).ToList()
            })
            .FirstOrDefaultAsync();

    public async Task<MovieDetails> CreateAsync(CreateMovieRequest request)
    {
        var genres = await context.Genres
            .Where(genre => request.GenreIds.Contains(genre.Id))
            .ToListAsync();

        var movie = new Movie
        {
            Title = request.Title,
            ReleaseYear = request.ReleaseYear,
            DurationMinutes = request.DurationMinutes,
            Genres = genres
        };

        context.Movies.Add(movie);
        await context.SaveChangesAsync();

        return new MovieDetails
        {
            Id = movie.Id,
            Title = movie.Title,
            ReleaseYear = movie.ReleaseYear,
            DurationMinutes = movie.DurationMinutes,
            Genres = genres.Select(genre => genre.Name).ToList()
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await context.Movies.FindAsync(id);
        if (movie is null)
        {
            return false;
        }

        context.Movies.Remove(movie);
        await context.SaveChangesAsync();
        return true;
    }
}
