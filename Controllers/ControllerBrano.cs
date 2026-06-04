
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Spotify.Models;
using Spotify.DTo;
using Spotify.DToCreate;
using Spotify.BranoSpotiSpoti;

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
    public ActionResult GetAllBrano([FromQuery] bool Prefer)
    {
        return Ok(services.GetAllBrano(Prefer));
    }

    [HttpGet("GetBranoByID/{id}")]
    public ActionResult GetBranoByID([FromRoute] Guid id)
    {
        var result = services.GetBranoByID(id);
        return Ok(result);
    }
    [HttpGet("GetFileByIdBrano/{id}")]
    public IActionResult GetFileByIdBrano([FromRoute] Guid id)
    {
        var fileBytes = services.GetFileByIdBrano(id);

        return File(fileBytes, "audio/mpeg");
    }

    [HttpGet("GetBranoByIdArtista/{id}")]
    public ActionResult GetBranoByIdArtista([FromRoute] Guid id)
    {
        var result = services.GetBranoByIdArtista(id);
        return Ok(result);
    }
    [HttpGet("GetBranoByIdAlbum/{id}")]
    public ActionResult GetBranoByIdAlbum([FromRoute] Guid id)
    {
        var result = services.GetBranoByIdAlbum(id);
        return Ok(result);
    }


    [HttpPut("ModifyBrano/{id}")]
    public ActionResult ModifyBrano([FromRoute] Guid id, [FromBody] BranoCreateDto dto)
    {
        services.ModifyBrano(id, dto);
        return Ok();
    }

    [HttpPut("UploadOnBrano/{id}")]
    public ActionResult UploadOnBrano([FromForm] UploadBranoDto dto, [FromRoute] Guid id)
    {
        services.UploadOnBrano(dto, id);
        return Ok();
    }
    [HttpPut("TogglePreferito/{id}")]
    public IActionResult TogglePreferito([FromRoute] Guid id)
    {
        services.TogglePreferito(id);
        return Ok();
    }
    [HttpDelete("DeleteBrano/{id}")]
    public ActionResult DeleteBrano([FromRoute] Guid id)
    {
        services.DeleteBrano(id);
        return Ok();
    }

    [HttpPost("AddBrano")]
    public IActionResult AddBrano([FromForm] BranoCreateDto dto, IFormFile file)
    {
        var result = services.AddBrano(dto, file);
        return Ok(result);
    }
}