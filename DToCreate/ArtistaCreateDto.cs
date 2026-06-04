
namespace Spotify.DToCreate;

public class ArtistaCreateDto
{
    public string nome_artista { get; set; } = string.Empty;
    public DateOnly data_nascita { get; set; }
    public string nazionalita { get; set; } = string.Empty;
}