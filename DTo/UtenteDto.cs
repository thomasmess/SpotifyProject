namespace Spotify.DTo;

public class UtenteDto
{
    public Guid id_utente { get; set; }
    public string tipo { get; set; } = string.Empty;
    public string username { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;

}