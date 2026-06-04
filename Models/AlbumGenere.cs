using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class AlbumGenere
{
    public Guid IdAlbum { get; set; }

    public Guid IdGenere { get; set; }

    public Guid IdAlbumGenere { get; set; }

    public virtual Album IdAlbumNavigation { get; set; } = null!;

    public virtual Genere IdGenereNavigation { get; set; } = null!;
}
