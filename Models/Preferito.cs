using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class Preferito
{
    public Guid IdPreferito { get; set; }

    public Guid IdUtente { get; set; }

    public Guid? IdBrano { get; set; }

    public Guid? IdAlbum { get; set; }

    public Guid? IdGenere { get; set; }

    public Guid? IdArtista { get; set; }

    public virtual Album? IdAlbumNavigation { get; set; }

    public virtual Artisti? IdArtistaNavigation { get; set; }

    public virtual Brano? IdBranoNavigation { get; set; }

    public virtual Genere? IdGenereNavigation { get; set; }

    public virtual Utente IdUtenteNavigation { get; set; } = null!;
}
