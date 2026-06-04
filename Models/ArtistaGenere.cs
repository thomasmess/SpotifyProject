using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class ArtistaGenere
{
    public Guid IdArtista { get; set; }

    public Guid IdGenere { get; set; }

    public Guid IdArtistaGenere { get; set; }

    public virtual Artisti IdArtistaNavigation { get; set; } = null!;

    public virtual Genere IdGenereNavigation { get; set; } = null!;
}
