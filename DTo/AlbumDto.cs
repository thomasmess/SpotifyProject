
namespace Spotify.DTo;

public class AlbumDto
{
    public Guid id_album { get; set; }
    public string titolo { get; set; } = string.Empty;
    public DateOnly? data_uscita { get; set; }
    public Boolean preferito { get; set; }
    public string? tipo { get; set; } = string.Empty;
    public List<ArtistaDto> artista { get; set; } = new List<ArtistaDto>();
    public List<GenereDto> genere { get; set; } = new List<GenereDto>();
    public List<BranoDto> brano { get; set; } = new List<BranoDto>();


}