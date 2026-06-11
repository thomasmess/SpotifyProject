using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spotify.Models;
using Spotify.DTo;
using Spotify.DToCreate;
using Spotify.Filters;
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
    [Authorization("USER", "ADMIN")]
    public ActionResult GetAllAlbum()
    {
        return Ok(services.GetAllAlbum());
    }
    [HttpGet("GetAlbumPreferiti")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetAlbumPreferiti()
    {
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            return Ok(services.GetAlbumPreferiti(idUtente));
        }
        else return BadRequest();
    }

    [HttpGet("GetAlbumByID/{id}")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetAlbumByID([FromRoute] Guid id)
    {
        var result = services.GetAlbumByID(id);
        return Ok(result);
    }

    [HttpGet("GetAlbumByIdArtista/{id}")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetAlbumByIdArtista([FromRoute] Guid id)
    {
        var result = services.GetAlbumByIdArtista(id);
        return Ok(result);
    }

    [HttpPost("AddAlbum")]
    [Authorization("ADMIN")]
    public ActionResult AddAlbum([FromBody] AlbumCreateDto dto)
    {
        var newalbum = services.AddAlbum(dto);
        return Ok(newalbum);
    }
    [HttpPut("TogglePreferitoAlbum/{id}")]
    [Authorization("USER", "ADMIN")]
    public IActionResult TogglePreferitoAlbum([FromRoute] Guid id)
    {
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (!Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            return BadRequest("Invalid or missing user ID claim.");
        }
        services.TogglePreferitoAlbum(id, idUtente);
        return Ok();
    }
    [HttpPut("ModifyAlbum/{id}")]
    [Authorization("ADMIN")]
    public ActionResult ModifyAlbum([FromRoute] Guid id, [FromBody] AlbumCreateDto dto)
    {
        services.ModifyAlbum(id, dto);
        return Ok();
    }

    [HttpDelete("DeleteAlbum/{id}")]
    [Authorization("ADMIN")]
    public ActionResult DeleteAlbum([FromRoute] Guid id)
    {
        services.DeleteAlbum(id);
        return Ok();
    }

}
