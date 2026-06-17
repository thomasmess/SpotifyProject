using System;
using System.Collections.Generic;

namespace Spotify.Models;

public partial class Utente
{
    public Guid IdUtente { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public virtual ICollection<Preferito> Preferitos { get; set; } = new List<Preferito>();

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
