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
            nome_genere = genere.NomeGenere ?? ""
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
    public List<GenereDto> GetAllGeneri()
    {
        var result = context.Generes
        .ToList()
        .Select(g => Get(g)).ToList();
        return result;
    }
    public List<GenereDto> GetGeneriPreferiti(Guid idUtente)
    {
        var result = context.Preferitos
            .Where(p => p.IdUtente == idUtente && p.IdGenere != null)
            .Select(p => p.IdGenereNavigation)
            .ToList()
            .Select(g => Get(g!))
            .ToList();

        return result;
    }
    public void TogglePreferitoGenere(Guid id, Guid idUtente)
    {
        var existed = context.Preferitos
            .FirstOrDefault(p => p.IdUtente == idUtente && p.IdGenere == id);

        if (existed != null)
        {
            context.Preferitos.Remove(existed);
        }
        else
        {
            var newpreferito = new Preferito
            {
                IdPreferito = Guid.NewGuid(),
                IdUtente = idUtente,
                IdGenere = id
            };
            context.Preferitos.Add(newpreferito);
        }

        context.SaveChanges();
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
