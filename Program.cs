using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
