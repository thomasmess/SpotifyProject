using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class AlbumArtistum
{
    public Guid IdArtista { get; set; }

    public Guid IdAlbum { get; set; }

    public Guid IdAlbumArtista { get; set; }

    public virtual Album IdAlbumNavigation { get; set; } = null!;

    public virtual Artisti IdArtistaNavigation { get; set; } = null!;
}
