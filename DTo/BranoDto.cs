namespace Spotify.DTo;

public class BranoDto
{
    public Guid id_brano { get; set; }
    public string titolo_brano { get; set; } = string.Empty;
    public int durata { get; set; }
    public string lingua { get; set; } = string.Empty;
    public int traccia_numero { get; set; }
    public Boolean? preferito { get; set; }
    public string? file_path { get; set; }
    public ArtistaDto artista { get; set; } = null!;
    public GenereDto? genere { get; set; }
    public AlbumDto? album { get; set; }


}