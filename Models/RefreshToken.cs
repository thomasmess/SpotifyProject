using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class RefreshToken
{
    public Guid IdToken { get; set; }

    public string? Token { get; set; }

    public Guid IdUtente { get; set; }

    public DateTime? DataScadenza { get; set; }

    public bool? Revocato { get; set; }

    public DateTime? DataCreazione { get; set; }

    public virtual Utente IdUtenteNavigation { get; set; } = null!;
}
