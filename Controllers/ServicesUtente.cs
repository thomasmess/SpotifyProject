using Spotify.Models;
using Spotify.DTo;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;

public class ServicesUtente
{
    private readonly AppDbContext context;
    private readonly IConfiguration configuration;

    public ServicesUtente(AppDbContext context, IConfiguration configuration)
    {
        this.context = context;
        this.configuration = configuration;
    }
    public UtenteDto Get(Utente utente)
    {
        return new UtenteDto
        {
            id_utente = utente.IdUtente,
            tipo = utente.Tipo,
            username = utente.Username,
            password = utente.Password
        };
    }
    public Utente AddUtente(UtenteCreateDto dto)
    {
        var user = context.Utentes
             .FirstOrDefault(a => a.Username == dto.username);
        if (user == null)
        {
            string? secretKey = configuration["Jwt:Key"];
            if (String.IsNullOrEmpty(secretKey))
                throw new NullReferenceException();
            var passwordHasher = new PasswordHasher<string>();
            var newutente = new Utente
            {
                IdUtente = Guid.NewGuid(),
                Tipo = "USER",
                Username = dto.username,
                Password = passwordHasher.HashPassword(secretKey, dto.password)
            };

            context.Utentes.Add(newutente);
            context.SaveChanges();
            return newutente;
        }
        else throw new Exception("Username già usato");
    }

    public LoginResponse LoginProcedure(UtenteCreateDto dto)
    {
        var user = context.Utentes
            .FirstOrDefault(a => a.Username == dto.username);

        if (user == null)
            throw new Exception("Utente non trovato");
        var passwordHasher = new PasswordHasher<string>();
        string? secretKey = configuration["Jwt:Key"];
        if (String.IsNullOrEmpty(secretKey))
            throw new NullReferenceException();

        var risultato = passwordHasher.VerifyHashedPassword(secretKey, user.Password, dto.password);
        if (risultato == PasswordVerificationResult.Success)
        {
            string? accessToken = CreateAccessToken(user);
            string? refreshToken = CreateRefreshToken(user.IdUtente);
            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

        }
        else throw new Exception("Password errata ");
    }
    public string CreateAccessToken(Utente user)
    {
        string? secretKey = configuration["Jwt:Key"];
        List<Claim> claimsList = new List<Claim>(){
        new Claim(JwtRegisteredClaimNames.Sub, user.Username),
        new Claim("IdUserLogged", user.IdUtente.ToString()),
        new Claim("UserTypeLogged", user.Tipo.ToString()),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var tokenJwt = new JwtSecurityToken(
            issuer: "SpotifyApi",
            audience: "SpotifyApiClient",
            claims: claimsList,
            expires: DateTime.Now.AddMinutes(1),
            signingCredentials: credentials
        );
        string accessToken = new JwtSecurityTokenHandler().WriteToken(tokenJwt);
        return accessToken;
    }

    public string CreateRefreshToken(Guid id)
    {
        var refreshToken = Guid.NewGuid().ToString() + Guid.NewGuid().ToString();

        var entity = new RefreshToken
        {
            IdToken = Guid.NewGuid(),
            Token = refreshToken,
            IdUtente = id,
            DataScadenza = DateTime.UtcNow.AddDays(7),
            DataCreazione = DateTime.UtcNow,
            Revocato = false
        };

        context.RefreshTokens.Add(entity);
        context.SaveChanges();

        return refreshToken;
    }

    public LoginResponse RefreshToken(string RefreshToken)
    {
        var refresh = context.RefreshTokens.FirstOrDefault(a => a.Token == RefreshToken && a.Revocato != true);
        if (refresh == null)
            throw new NullReferenceException("Token Inesistente ");
        else if (refresh.DataScadenza < DateTime.UtcNow)
        {
            refresh.Revocato = true;
            context.SaveChanges();
            throw new Exception("Refresh Token Scaduto");
        }
        var user = context.Utentes.FirstOrDefault(a => a.IdUtente == refresh.IdUtente);
        if (user == null)
            throw new NullReferenceException("Utente Inesistente");
        refresh.Revocato = true;
        context.SaveChanges();
        var accessToken = CreateAccessToken(user);
        var refreshToken = CreateRefreshToken(user.IdUtente);

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };

    }

}