
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spotify.Models;
using Spotify.DTo;
using Spotify.DToCreate;
using Spotify.Filters;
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
    [Authorization("USER", "ADMIN")]
    public ActionResult GetAllArtisti()
    {
        return Ok(services.GetAllArtisti());
    }

    [HttpGet("GetArtistiPreferiti")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetArtistiPreferiti()
    {
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            return Ok(services.GetArtistiPreferiti(idUtente));
        }
        else return BadRequest();
    }

    [HttpGet("GetArtistiByID/{id}")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetArtistiByID([FromRoute] Guid id)
    {
        var result = services.GetArtistaByID(id);
        return Ok(result);
    }
    [HttpGet("GetArtistiByIdAlbum/{id}")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetArtistiByIdAlbum([FromRoute] Guid id)
    {
        var result = services.GetArtistaByIdAlbum(id);
        return Ok(result);
    }

    [HttpPost("AddArtista")]
    [Authorization("ADMIN")]
    public ActionResult AddArtista([FromBody] ArtistaCreateDto dto)
    {
        var newartista = services.AddArtista(dto);
        return Ok(newartista);
    }
    [HttpPut("TogglePreferitoArtista/{id}")]
    [Authorization("USER", "ADMIN")]
    public IActionResult TogglePreferitoArtista([FromRoute] Guid id)
    {
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            services.TogglePreferitoArtista(id, idUtente);
            return Ok(); ;
        }
        else return BadRequest();
    }

    [HttpPut("ModifyArtista/{id}")]
    [Authorization("ADMIN")]
    public ActionResult ModifyArtista([FromRoute] Guid id, [FromBody] ArtistaCreateDto dto)
    {
        services.ModifyArtista(id, dto);
        return Ok();
    }

    [HttpDelete("DeleteArtista/{id}")]
    [Authorization("ADMIN")]
    public ActionResult DeleteArtista([FromRoute] Guid id)
    {
        services.DeleteArtista(id);
        return Ok();
    }
}