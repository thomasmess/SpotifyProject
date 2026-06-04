namespace Spotify.DToCreate;

public class BranoCreateDto
{
    public string titolo_brano { get; set; } = string.Empty;
    public int durata { get; set; }
    public string lingua { get; set; } = string.Empty;
    public int traccia_numero { get; set; }
    public Guid id_artista { get; set; }
    public Guid? id_genere { get; set; }

}