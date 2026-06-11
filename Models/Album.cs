using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class Album
{
    public Guid IdAlbum { get; set; }

    public string Titolo { get; set; } = null!;

    public DateOnly? DataUscita { get; set; }

    public string? Tipo { get; set; }

    public virtual ICollection<AlbumArtistum> AlbumArtista { get; set; } = new List<AlbumArtistum>();

    public virtual ICollection<AlbumGenere> AlbumGeneres { get; set; } = new List<AlbumGenere>();

    public virtual ICollection<Brano> Branos { get; set; } = new List<Brano>();

    public virtual ICollection<Preferito> Preferitos { get; set; } = new List<Preferito>();
}
