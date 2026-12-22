using Microsoft.AspNetCore.Mvc;
using StreamingApi.Dtos;
using StreamingApi.Services;

namespace StreamingApi.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController(MovieService movieService, MovieQueries movieQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<MovieListItem>>> GetAll() => Ok(await movieService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MovieDetails>> GetById(int id)
    {
        var movie = await movieService.GetByIdAsync(id);
        return movie is null ? NotFound() : Ok(movie);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<MovieListItem>>> Search(string text) => Ok(await movieQueries.SearchAsync(text));

    [HttpGet("ranking")]
    public async Task<ActionResult<IEnumerable<MovieRankingItem>>> GetRanking() => Ok(await movieQueries.GetRankingAsync());

    [HttpPost]
    public async Task<ActionResult<MovieDetails>> Create(CreateMovieRequest request)
    {
        var movie = await movieService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
    }

    [HttpPatch("{id:int}/duration")]
    public async Task<IActionResult> UpdateDuration(int id, UpdateDurationRequest request) =>
        await movieQueries.UpdateDurationAsync(id, request.DurationMinutes) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await movieService.DeleteAsync(id) ? NoContent() : NotFound();
}
