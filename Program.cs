
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Spotify.Models;
using Spotify.UtenteSpoti;
using Spotify.GenereSpoti;
using Spotify.ArtistaSpoti;
using Spotify.AlbumSpoti;
using Spotify.BranoSpotiSpoti;
var builder = WebApplication.CreateBuilder(args);
string? jwtKey = builder.Configuration["Jwt:Key"];
string? audiance = builder.Configuration["Jwt:Audience"];
string? issuer = builder.Configuration["Jwt:Issuer"];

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
        ValidIssuer = issuer,
        ValidAudience = audiance,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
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
    options.AllowAnyMethod().AllowAnyHeader().AllowAnyOrigin();
});
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
