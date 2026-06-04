using Microsoft.AspNetCore.Http.HttpResults;
using Spotify.Models;
using Spotify.DToCreate;
using Spotify.DTo;
using Microsoft.EntityFrameworkCore;
namespace Spotify.GenereSpoti;

public class ServicesGenere
{
    private readonly AppDbContext context;

    public ServicesGenere(AppDbContext context)
    {
        this.context = context;
    }

    public GenereDto Get(Genere genere)
    {
        return new GenereDto
        {
            id_genere = genere.IdGenere,
            nome_genere = genere.NomeGenere ?? "",
            preferito = genere.Preferito ?? false
        };
    }
    public Genere AddGenere(GenereCreateDto genere)
    {
        var newgenere = new Genere
        {
            IdGenere = Guid.NewGuid(),
            NomeGenere = genere.nome_genere
        };
        context.Generes.Add(newgenere);
        context.SaveChanges();
        return newgenere;
    }
    public List<GenereDto> GetAllGeneri(bool Prefer)
    {
        var result = context.Generes.AsQueryable();
        if (Prefer == true)
            result = result.Where(a => a.Preferito == true);
        return result.ToList()
        .Select(g => Get(g)).ToList();
    }
    public void TogglePreferitoGenere(Guid id)
    {
        var existingGenere = context.Generes.Find(id);
        if (existingGenere != null)
        {
            existingGenere.Preferito = !existingGenere.Preferito;
            context.SaveChanges();
        }
    }
    public void ModifyGenere(Guid id, GenereCreateDto dto)
    {
        var existingGenere = context.Generes.Find(id);
        if (existingGenere != null)
        {
            existingGenere.NomeGenere = dto.nome_genere;
            context.SaveChanges();
        }
    }
    public GenereDto GetGenereByID(Guid id)
    {
        var genere = context.Generes.Find(id);
        if (genere == null)
        {
            throw new Exception("Genere non trovato");
        }
        return Get(genere);
    }
    public List<GenereDto> GetGenereByIdAlbum(Guid id)
    {
        var genere = context.Generes
        .Include(g => g.AlbumGeneres)
        .ThenInclude(a => a.IdAlbumNavigation)
        .Where(b => b.AlbumGeneres.Any(a => a.IdAlbum == id))
        .ToList()
        .Select(genere => Get(genere)).ToList();

        if (genere == null)
        {
            throw new Exception("Genere non trovato");
        }
        return genere;

    }
    public void DeleteGeneri(Guid id)
    {
        var genere = context.Generes
        .Include(a => a.ArtistaGeneres)
        .Include(a => a.AlbumGeneres)
        .FirstOrDefault(g => g.IdGenere == id);
        if (genere == null)
        {
            return;
        }
        context.ArtistaGeneres.RemoveRange(genere.ArtistaGeneres);
        context.AlbumGeneres.RemoveRange(genere.AlbumGeneres);
        // foreach (var gen in genere.ArtistaGeneres)
        // {
        //     context.ArtistaGeneres.Remove(gen);
        // }
        // foreach (var gen in genere.AlbumGeneres)
        // {
        //     context.AlbumGeneres.Remove(gen);
        // }
        context.Generes.Remove(genere);
        context.SaveChanges();
    }
}
