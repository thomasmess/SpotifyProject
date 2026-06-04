using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spotify.Models;
using Spotify.DTo;
using Spotify.DToCreate;
namespace Spotify.AlbumSpoti;

[ApiController]
[Route("api/[controller]")]
public class AlbumController : ControllerBase
{
    private readonly ServicesAlbum services;
    private readonly AppDbContext context;

    public AlbumController(ServicesAlbum services, AppDbContext context)
    {
        this.context = context;
        this.services = services;
    }
    [HttpGet("GetAllAlbum")]
    public ActionResult GetAllAlbum([FromQuery] bool Prefer)
    {
        return Ok(services.GetAllAlbum(Prefer));
    }


    [HttpGet("GetAlbumByID/{id}")]
    public ActionResult GetAlbumByID([FromRoute] Guid id)
    {
        var result = services.GetAlbumByID(id);
        return Ok(result);
    }

    [HttpGet("GetAlbumByIdArtista/{id}")]
    public ActionResult GetAlbumByIdArtista([FromRoute] Guid id)
    {
        var result = services.GetAlbumByIdArtista(id);
        return Ok(result);
    }

    [HttpPost("AddAlbum")]
    public ActionResult AddAlbum([FromBody] AlbumCreateDto dto)
    {
        var newalbum = services.AddAlbum(dto);
        return Ok(newalbum);
    }
    [HttpPut("TogglePreferitoAlbum/{id}")]
    public IActionResult TogglePreferitoAlbum([FromRoute] Guid id)
    {
        services.TogglePreferitoAlbum(id);
        return Ok();
    }
    [HttpPut("ModifyAlbum/{id}")]
    public ActionResult ModifyAlbum([FromRoute] Guid id, [FromBody] AlbumCreateDto dto)
    {
        services.ModifyAlbum(id, dto);
        return Ok();
    }

    [HttpDelete("DeleteAlbum/{id}")]
    public ActionResult DeleteAlbum([FromRoute] Guid id)
    {
        services.DeleteAlbum(id);
        return Ok();
    }

}
