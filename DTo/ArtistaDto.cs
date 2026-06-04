namespace Spotify.DTo;

public class ArtistaDto
{
    public Guid id_artista { get; set; }
    public string nome_artista { get; set; } = string.Empty;
    public Boolean preferito { get; set; }
    public DateOnly? data_nascita { get; set; }
    public string nazionalita { get; set; } = string.Empty;
}