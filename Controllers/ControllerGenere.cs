using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spotify.Models;
using Spotify.DTo;
using Spotify.DToCreate;
using Spotify.Filters;
namespace Spotify.GenereSpoti;

[ApiController]
[Route("api/[controller]")]
[Authorization]
public class GenereController : ControllerBase
{

    private readonly ServicesGenere services;
    private readonly AppDbContext context;

    public GenereController(ServicesGenere services, AppDbContext context)
    {
        this.context = context;
        this.services = services;
    }

    [HttpGet("GetAllGeneri")]
    public ActionResult GetAllGeneri()
    {
        return Ok(services.GetAllGeneri());
    }
    [HttpGet("GetGeneriPreferiti")]
    public ActionResult GetGeneriPreferiti()
    {   //Prendo idutente dal claim personalizzato impostato del token 
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            return Ok(services.GetGeneriPreferiti(idUtente));
        }
        else return BadRequest();
    }

    [HttpGet("GetGenereById/{id}")]

    public ActionResult GetGenereByID([FromRoute] Guid id)
    {
        var result = services.GetGenereByID(id);
        return Ok(result);
    }

    [HttpGet("GetGenereByIdAlbum/{id}")]
    public ActionResult GetGenereByIdAlbum([FromRoute] Guid id)
    {
        var result = services.GetGenereByIdAlbum(id);
        return Ok(result);
    }

    [HttpPost("AddGenere")]
    public ActionResult AddGenere([FromBody] GenereCreateDto dto)
    {
        var newgeneri = services.AddGenere(dto);
        return Ok(newgeneri);
    }
    [HttpPut("TogglePreferitoGenere/{id}")]
    public IActionResult TogglePreferitoGenere([FromRoute] Guid id)
    {
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            services.TogglePreferitoGenere(id, idUtente);
            return Ok(); ;
        }
        else return BadRequest();


    }

    [HttpPut("ModifyGenere/{id}")]
    public ActionResult ModifyGenere([FromRoute] Guid id, [FromBody] GenereCreateDto dto)
    {
        services.ModifyGenere(id, dto);
        return Ok();
    }

    [HttpDelete("DeleteGeneri/{id}")]

    public ActionResult DeleteGeneri([FromRoute] Guid id)
    {
        services.DeleteGeneri(id);
        return Ok();
    }

}
