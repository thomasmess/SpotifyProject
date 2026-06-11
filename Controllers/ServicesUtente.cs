using Spotify.Models;
using Spotify.DTo;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;

public class ServicesUtente
{
    private readonly AppDbContext context;
    public ServicesUtente(AppDbContext context)
    {
        this.context = context;
    }
    public UtenteDto Get(Utente utente)
    {
        return new UtenteDto
        {
            id_utente = utente.IdUtente,
            username = utente.Username,
            password = utente.Password
        };
    }
    public Utente? AddUtente(UtenteCreateDto dto)
    {
        var user = context.Utentes
             .FirstOrDefault(a => a.Username == dto.username);
        if (user == null)
        {
            var newutente = new Utente
            {
                IdUtente = Guid.NewGuid(),
                Username = dto.username,
                Password = dto.password
            };
            context.Utentes.Add(newutente);
            context.SaveChanges();
            return newutente;
        }
        else return null;
    }

    public string? LoginProcedure(UtenteCreateDto dto)
    {
        var user = context.Utentes
            .FirstOrDefault(a => a.Username == dto.username && a.Password == dto.password);
        if (user != null)
        {
            List<Claim> claimsList = new List<Claim>(){
            new Claim(JwtRegisteredClaimNames.Sub, dto.username),//sub 
            new Claim("IdUserLogged", user.IdUtente.ToString()),//Campi personalizzati
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())//Jti
        };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("megustaspotifyapimuchisimomegustaspotifyapimuchisimo"));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var tokenJwt = new JwtSecurityToken(
                issuer: "SpotifyApi",
                audience: "SpotifyApiClient",
                claims: claimsList,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(tokenJwt);
        }
        else return null;
    }



}