namespace Spotify.DTo;

public class GenereDto
{
    public Guid id_genere { get; set; }
    public Boolean preferito { get; set; }
    public string nome_genere { get; set; } = string.Empty;
}