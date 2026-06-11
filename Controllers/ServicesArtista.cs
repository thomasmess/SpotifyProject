
using Spotify.Models;
using Spotify.DToCreate;
using Spotify.DTo;
using Microsoft.EntityFrameworkCore;


namespace Spotify.ArtistaSpoti;

public class ServicesArtista
{
    private readonly AppDbContext context;

    public ServicesArtista(AppDbContext context)
    {
        this.context = context;
    }
    public ArtistaDto Get(Artisti artisti)
    {
        return new ArtistaDto
        {
            id_artista = artisti.IdArtista,
            nome_artista = artisti.NomeArtista,
            data_nascita = artisti.DataNascita ?? null,
            nazionalita = artisti.Nazionalita ?? ""

        };
    }
    public List<ArtistaDto> GetAllArtisti()
    {
        var result = context.Artistis
        .ToList()
        .Select(artista => Get(artista))
        .ToList();
        return result;
    }

    public List<ArtistaDto> GetArtistiPreferiti(Guid idUtente)
    {
        var result = context.Preferitos
        .Where(p => p.IdUtente == idUtente && p.IdArtista != null)
        .Select(p => p.IdArtistaNavigation)
        .ToList()
        .Select(a => Get(a!))
        .ToList();
        return result;
    }
    public List<ArtistaDto> GetArtistaByIdAlbum(Guid id)
    {
        var result = context.Artistis
        .Include(a => a.AlbumArtista)
        .ThenInclude(a => a.IdAlbumNavigation)
        .Where(a => a.AlbumArtista.Any(aa => aa.IdAlbum == id))
        .ToList()
        .Select(artista => Get(artista))
        .ToList();
        if (result == null)
        {
            throw new Exception("Artista non trovato");
        }
        return result;
    }
    public ArtistaDto GetArtistaByID(Guid id)
    {

        var result = context.Artistis.Find(id);
        if (result == null)
        {
            throw new Exception("Artista not found");
        }
        var a = Get(result);
        return a;
    }
    public Artisti AddArtista(ArtistaCreateDto dto)
    {
        var newartista = new Artisti
        {
            IdArtista = Guid.NewGuid(),
            NomeArtista = dto.nome_artista,
            DataNascita = dto.data_nascita,
            Nazionalita = dto.nazionalita
        };
        context.Artistis.Add(newartista);
        context.SaveChanges();
        return newartista;
    }
    public void TogglePreferitoArtista(Guid id, Guid idUtente)
    {
        var existed = context.Preferitos
             .FirstOrDefault(p => p.IdUtente == idUtente && p.IdArtista == id);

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
                IdArtista = id
            };
            context.Preferitos.Add(newpreferito);
        }
        context.SaveChanges();
    }
    public void ModifyArtista(Guid id, ArtistaCreateDto dto)
    {
        var existingArtista = context.Artistis.Find(id);
        if (existingArtista != null)
        {
            existingArtista.NomeArtista = dto.nome_artista;
            existingArtista.DataNascita = dto.data_nascita;
            existingArtista.Nazionalita = dto.nazionalita;
            context.SaveChanges();
        }
    }
    public void DeleteArtista(Guid id)
    {
        var artista = context.Artistis
        .Include(a => a.AlbumArtista)
        .Include(a => a.Branos)
        .FirstOrDefault(a => a.IdArtista == id);

        if (artista == null)
            return;

        if (artista.AlbumArtista != null)
        {
            context.AlbumArtista.RemoveRange(artista.AlbumArtista);// al posto di fare foreach per ogni elemento di albumartista e poi Remove singolo uso RemoveRange 
        }
        if (artista.Branos != null)
        {
            context.Branos.RemoveRange(artista.Branos);
        }

        context.Artistis.Remove(artista);
        context.SaveChanges();
    }

}
