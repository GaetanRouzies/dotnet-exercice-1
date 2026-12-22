using Microsoft.AspNetCore.Mvc;
using StreamingApi.Dtos;
using StreamingApi.Models;
using StreamingApi.Services;

namespace StreamingApi.Controllers;

[ApiController]
[Route("api/tv-list")]
public class TvShowsController : ControllerBase
{
    private readonly TvShowService _service;
    private readonly TvShowQueries _q;

    public TvShowsController(TvShowService service, TvShowQueries q)
    {
        _service = service;
        _q = q;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var res = _service.getAll();
        return Ok(res);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var data = await _service.GetData(id);
        return Ok(data);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(string text)
    {
        var res = await _q.Search(text);
        return Ok(res);
    }

    [HttpGet("ranking")]
    public async Task<IActionResult> Ranking()
    {
        var res = await _q.Ranking();
        return Ok(res);
    }

    [HttpPost]
    public IActionResult Post(TvShow data)
    {
        var res = _service.Create(data);
        return Ok(res);
    }

    [HttpPatch("{id}/seasons")]
    public async Task<IActionResult> Patch(int id, UpdateSeasonsRequest data)
    {
        await _q.UpdateSeasons(id, data.Seasons);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.Delete(id);
        return Ok();
    }
}
