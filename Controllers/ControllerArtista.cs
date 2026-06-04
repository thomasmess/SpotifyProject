
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spotify.Models;
using Spotify.DTo;
using Spotify.DToCreate;

namespace Spotify.ArtistaSpoti;


[ApiController]
[Route("api/[controller]")]
public class ArtistaController : ControllerBase
{
    private readonly ServicesArtista services;
    private readonly AppDbContext context;

    public ArtistaController(ServicesArtista services, AppDbContext context)
    {
        this.context = context;
        this.services = services;
    }

    [HttpGet("GetAllArtisti")]
    public ActionResult GetAllArtisti([FromQuery] bool Prefer)
    {
        return Ok(services.GetAllArtisti(Prefer));
    }

    [HttpGet("GetArtistiByID/{id}")]
    public ActionResult GetArtistiByID([FromRoute] Guid id)
    {
        var result = services.GetArtistaByID(id);
        return Ok(result);
    }
    [HttpGet("GetArtistiByIdAlbum/{id}")]
    public ActionResult GetArtistiByIdAlbum([FromRoute] Guid id)
    {
        var result = services.GetArtistaByIdAlbum(id);
        return Ok(result);
    }

    [HttpPost("AddArtista")]
    public ActionResult AddArtista([FromBody] ArtistaCreateDto dto)
    {
        var newartista = services.AddArtista(dto);
        return Ok(newartista);
    }
    [HttpPut("TogglePreferitoArtista/{id}")]
    public IActionResult TogglePreferitoArtista([FromRoute] Guid id)
    {
        services.TogglePreferitoArtista(id);
        return Ok();
    }

    [HttpPut("ModifyArtista/{id}")]
    public ActionResult ModifyArtista([FromRoute] Guid id, [FromBody] ArtistaCreateDto dto)
    {
        services.ModifyArtista(id, dto);
        return Ok();
    }

    [HttpDelete("DeleteArtista/{id}")]
    public ActionResult DeleteArtista([FromRoute] Guid id)
    {
        services.DeleteArtista(id);
        return Ok();
    }
}