using Microsoft.AspNetCore.Mvc;
using Spotify.Models;
using Spotify.DTo;

using Microsoft.AspNetCore.Authorization;


[ApiController]
[Route("api/[controller]")]
public class UtenteController : ControllerBase
{
    private readonly ServicesUtente services;
    private readonly AppDbContext context;
    public UtenteController(ServicesUtente services, AppDbContext context)
    {
        this.context = context;
        this.services = services;
    }

    [HttpPost("Login")]
    public IActionResult LoginProcedure([FromBody] UtenteCreateDto dto)
    {
        var token = services.LoginProcedure(dto);
        if (token != null)
            return Ok(token);
        else
            return Unauthorized("Credenziali non valide");
    }

    [HttpPost("Registrazione")]
    public ActionResult AddUtente([FromBody] UtenteCreateDto dto)
    {
        var newutente = services.AddUtente(dto);
        if (newutente != null)
            return Ok(newutente);
        else return Unauthorized("Username già usato");
    }
    [HttpPost("Refresh")]
    public IActionResult RefreshToken([FromBody] string refreshToken)
    {
        try
        {
            var token = services.RefreshToken(refreshToken);
            return Ok(token);
        }
        catch (NullReferenceException ex)
        {
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }

}