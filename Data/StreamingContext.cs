using Microsoft.EntityFrameworkCore;
using StreamingApi.Models;

namespace StreamingApi.Data;

public class StreamingContext(DbContextOptions<StreamingContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<TvShow> TvShows => Set<TvShow>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<MovieReview> MovieReviews => Set<MovieReview>();
    public DbSet<TvShowReview> TvShowReviews => Set<TvShowReview>();
}
