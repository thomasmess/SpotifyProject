using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class Brano
{
    public Guid IdBrano { get; set; }

    public string Titolo { get; set; } = null!;

    public string? Lingua { get; set; }

    public int? TracciaNumero { get; set; }

    public Guid? IdGenere { get; set; }

    public Guid IdArtista { get; set; }

    public int? Durata { get; set; }

    public Guid? IdAlbum { get; set; }

    public string? Filepath { get; set; }

    public virtual Album? IdAlbumNavigation { get; set; }

    public virtual Artisti IdArtistaNavigation { get; set; } = null!;

    public virtual Genere? IdGenereNavigation { get; set; }

    public virtual ICollection<Preferito> Preferitos { get; set; } = new List<Preferito>();
}
