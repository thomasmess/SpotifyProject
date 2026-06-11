namespace Spotify.DToCreate;

public class PreferitoCreateDto
{
    public Guid IdUtente { get; set; }

    public Guid? IdBrano { get; set; }

    public Guid? IdAlbum { get; set; }

    public Guid? IdGenere { get; set; }

    public Guid? IdArtista { get; set; }
}