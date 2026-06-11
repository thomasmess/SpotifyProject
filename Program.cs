
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Spotify.Models;
using Spotify.GenereSpoti;
using Spotify.ArtistaSpoti;
using Spotify.AlbumSpoti;
using Spotify.BranoSpotiSpoti;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ServicesGenere>();
builder.Services.AddScoped<ServicesArtista>();
builder.Services.AddScoped<ServicesAlbum>();
builder.Services.AddScoped<ServicesBrano>();
builder.Services.AddScoped<ServicesUtente>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "SpotifyApi",
        ValidAudience = "SpotifyApiClient",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("megustaspotifyapimuchisimomegustaspotifyapimuchisimo"))
    };
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("❌ JWT ERROR: " + context.Exception.Message);
            return Task.CompletedTask;
        }
    };
});
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors(options =>
{
    options.AllowAnyMethod().AllowAnyHeader();//uso della CORS policy per qualsiasi indirizzo con *( non serve perchè ho Vite) , per qualsiasi tipo di endpoint e per qualsiasi header (Sopratutto per Authorization : bearer)
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
