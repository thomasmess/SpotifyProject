
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spotify.Models;
using Spotify.DTo;
using Spotify.DToCreate;
using Spotify.BranoSpotiSpoti;
using Spotify.Filters;
namespace Spotify.BranoSpoti;


[ApiController]
[Route("api/[controller]")]

public class BranoController : ControllerBase
{
    private readonly ServicesBrano services;
    private readonly AppDbContext context;

    public BranoController(ServicesBrano services, AppDbContext context)
    {
        this.context = context;
        this.services = services;
    }
    [HttpGet("GetAllBrano")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetAllBrano()
    {
        return Ok(services.GetAllBrano());
    }
    [HttpGet("GetBraniPreferiti")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetBraniPreferiti()
    {
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            return Ok(services.GetBraniPreferiti(idUtente));
        }
        else return BadRequest();
    }
    [HttpGet("GetBranoByID/{id}")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetBranoByID([FromRoute] Guid id)
    {
        var result = services.GetBranoByID(id);
        return Ok(result);
    }
    [HttpGet("GetFileByIdBrano/{id}")]
    [Authorization("USER", "ADMIN")]
    public IActionResult GetFileByIdBrano([FromRoute] Guid id)
    {
        var fileBytes = services.GetFileByIdBrano(id);

        return File(fileBytes, "audio/mpeg");
    }

    [HttpGet("GetBranoByIdArtista/{id}")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetBranoByIdArtista([FromRoute] Guid id)
    {
        var result = services.GetBranoByIdArtista(id);
        return Ok(result);
    }
    [HttpGet("GetBranoByIdAlbum/{id}")]
    [Authorization("USER", "ADMIN")]
    public ActionResult GetBranoByIdAlbum([FromRoute] Guid id)
    {
        var result = services.GetBranoByIdAlbum(id);
        return Ok(result);
    }


    [HttpPut("ModifyBrano/{id}")]
    [Authorization("ADMIN")]
    public ActionResult ModifyBrano([FromRoute] Guid id, [FromBody] BranoCreateDto dto)
    {
        services.ModifyBrano(id, dto);
        return Ok();
    }

    [HttpPut("UploadOnBrano/{id}")]
    [Authorization("ADMIN")]
    public ActionResult UploadOnBrano([FromForm] UploadBranoDto dto, [FromRoute] Guid id)
    {
        services.UploadOnBrano(dto, id);
        return Ok();
    }
    [HttpPut("TogglePreferitoBrano/{id}")]
    [Authorization("USER", "ADMIN")]
    public IActionResult TogglePreferitoBrano([FromRoute] Guid id)
    {
        var claims = HttpContext.User.Claims;
        var idUtenteValue = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        if (Guid.TryParse(idUtenteValue, out Guid idUtente))
        {
            services.TogglePreferitoBrano(id, idUtente);
            return Ok(); ;
        }
        else return BadRequest();
    }
    [HttpDelete("DeleteBrano/{id}")]
    [Authorization("ADMIN")]
    public ActionResult DeleteBrano([FromRoute] Guid id)
    {
        services.DeleteBrano(id);
        return Ok();
    }

    [HttpPost("AddBrano")]
    [Authorization("ADMIN")]
    public IActionResult AddBrano([FromForm] BranoCreateDto dto, IFormFile file)
    {
        var result = services.AddBrano(dto, file);
        return Ok(result);
    }
}