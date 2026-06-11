using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class Genere
{
    public string NomeGenere { get; set; } = null!;

    public Guid IdGenere { get; set; }

    public virtual ICollection<AlbumGenere> AlbumGeneres { get; set; } = new List<AlbumGenere>();

    public virtual ICollection<ArtistaGenere> ArtistaGeneres { get; set; } = new List<ArtistaGenere>();

    public virtual ICollection<Brano> Branos { get; set; } = new List<Brano>();

    public virtual ICollection<Preferito> Preferitos { get; set; } = new List<Preferito>();
}
