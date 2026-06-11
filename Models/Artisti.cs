using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class Artisti
{
    public string NomeArtista { get; set; } = null!;

    public Guid IdArtista { get; set; }

    public DateOnly? DataNascita { get; set; }

    public string? Nazionalita { get; set; }

    public virtual ICollection<AlbumArtistum> AlbumArtista { get; set; } = new List<AlbumArtistum>();

    public virtual ICollection<ArtistaGenere> ArtistaGeneres { get; set; } = new List<ArtistaGenere>();

    public virtual ICollection<Brano> Branos { get; set; } = new List<Brano>();

    public virtual ICollection<Preferito> Preferitos { get; set; } = new List<Preferito>();
}
