using Microsoft.EntityFrameworkCore;
using StreamingApi.Data;
using StreamingApi.Dtos;
using StreamingApi.Models;

namespace StreamingApi.Services;

public class TvShowService
{
    private readonly StreamingContext _context;

    public TvShowService(StreamingContext context)
    {
        _context = context;
    }

    public List<TvShowDto> getAll()
    {
        var list = _context.TvShows.ToList();
        var res = new List<TvShowDto>();

        foreach (var x in list)
        {
            var n = _context.TvShowReviews.Where(r => r.TvShowId == x.Id).ToList().Count;

            res.Add(new TvShowDto
            {
                Id = x.Id,
                Title = x.Title,
                ReleaseYear = x.ReleaseYear,
                Seasons = x.Seasons,
                ReviewCount = n
            });
        }

        return res;
    }

    public async Task<TvShow?> GetData(int id)
    {
        var data = await _context.TvShows.FirstOrDefaultAsync(x => x.Id == id);
        return data;
    }

    public TvShow Create(TvShow data)
    {
        _context.TvShows.Add(data);
        return data;
    }

    public async Task Delete(int id)
    {
        var data = await _context.TvShows.FindAsync(id);
        _context.TvShows.Remove(data!);
        _context.SaveChangesAsync();
    }
}
