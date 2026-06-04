namespace Spotify.DToCreate;

public class AlbumCreateDto
{
    public string titolo { get; set; } = string.Empty;
    public DateOnly data_uscita { get; set; }
    public string tipo { get; set; } = string.Empty;
    public List<Guid> ids_artisti { get; set; } = new List<Guid>();
    public List<Guid> ids_genere { get; set; } = new List<Guid>();
    public List<Guid> ids_brani { get; set; } = new List<Guid>();
}