using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Spotify.Models;
using Spotify.DToCreate;
using Spotify.DTo;
using Spotify.ArtistaSpoti;
using Spotify.BranoSpotiSpoti;
using Spotify.GenereSpoti;


namespace Spotify.AlbumSpoti;

public class ServicesAlbum
{
    private readonly AppDbContext context;
    private readonly ServicesArtista servicesArtista;
    private readonly ServicesBrano servicesBrano;
    private readonly ServicesGenere servicesGenere;

    public ServicesAlbum(AppDbContext context, ServicesArtista servicesArtista, ServicesGenere servicesGenere, ServicesBrano servicesBrano)
    {
        this.servicesArtista = servicesArtista;
        this.servicesGenere = servicesGenere;
        this.servicesBrano = servicesBrano;
        this.context = context;
    }

    public AlbumDto Get(Album album)
    {
        if (album == null)
            throw new ArgumentNullException(nameof(album));

        var artisti = album.AlbumArtista.Select(aa => servicesArtista.Get(aa.IdArtistaNavigation)).ToList();
        var generi = album.AlbumGeneres.Where(aa => aa.IdGenereNavigation != null).Select(aa => servicesGenere.Get(aa.IdGenereNavigation)).ToList();
        var brani = album.Branos.Select(b => servicesBrano.GetBranoByID(b.IdBrano)).ToList();
        return new AlbumDto
        {
            id_album = album.IdAlbum,
            titolo = album.Titolo ?? "",
            data_uscita = album.DataUscita ?? null,
            tipo = album.Tipo ?? "",
            artista = artisti,
            genere = generi,
            brano = brani
        };
    }
    public List<AlbumDto> GetAllAlbum()
    {
        var result = context.Albums
        .Include(a => a.AlbumArtista)
        .ThenInclude(a => a.IdArtistaNavigation)
        .Include(a => a.AlbumGeneres)
        .ThenInclude(a => a.IdGenereNavigation)
        .Include(a => a.Branos)
        .ToList()
        .Select(album => Get(album!))
        .ToList();
        return result;
    }

    public List<AlbumDto> GetAlbumPreferiti(Guid idUtente)
    {
        var result = context.Preferitos
        .Where(p => p.IdUtente == idUtente && p.IdAlbum != null)
        .Select(p => p.IdAlbumNavigation)
        .ToList()
        .Select(a => Get(a!))
        .ToList();
        return result;
    }

    public List<AlbumDto> GetAlbumByIdArtista(Guid id)
    {
        var album = context.Albums
        .Include(a => a.AlbumArtista)
        .ThenInclude(a => a.IdArtistaNavigation)
        .Include(a => a.AlbumGeneres)
        .ThenInclude(a => a.IdGenereNavigation)
        .Include(a => a.Branos)
        .Where(a => a.AlbumArtista.Any(aa => aa.IdArtista == id))
        .ToList()
        .Where(a => a != null)
        .Select(album => Get(album!))
        .ToList();
        if (album == null)
        {
            throw new Exception("Album non trovato");
        }
        return album;
    }
    public AlbumDto GetAlbumByID(Guid id)
    {
        var album = context.Albums.Include(a => a.AlbumArtista)
        .ThenInclude(a => a.IdArtistaNavigation)
        .Include(a => a.AlbumGeneres)
        .ThenInclude(a => a.IdGenereNavigation)
        .Include(a => a.Branos)
        .FirstOrDefault(a => a.IdAlbum == id);
        if (album == null)
        {
            throw new Exception("Album non trovato");
        }
        return Get(album);
    }
    public AlbumDto AddAlbum(AlbumCreateDto dto)
    {
        var newalbum = new Album
        {
            IdAlbum = Guid.NewGuid(),
            Titolo = dto.titolo,
            Tipo = dto.tipo,
            DataUscita = dto.data_uscita
        };

        context.Albums.Add(newalbum);
        foreach (var idArtista in dto.ids_artisti)
        {
            context.AlbumArtista.Add(new AlbumArtistum
            {
                IdAlbumArtista = Guid.NewGuid(),
                IdAlbum = newalbum.IdAlbum,
                IdArtista = idArtista
            });
        }
        foreach (var idGenere in dto.ids_genere)
        {
            context.AlbumGeneres.Add(new AlbumGenere
            {
                IdAlbumGenere = Guid.NewGuid(),
                IdAlbum = newalbum.IdAlbum,
                IdGenere = idGenere
            });
        }

        var brani = context.Branos.Where(b => dto.ids_brani.Contains(b.IdBrano));

        foreach (var brano in brani)
        {
            brano.IdAlbum = newalbum.IdAlbum;
        }
        context.SaveChanges();
        return GetAlbumByID(newalbum.IdAlbum);
    }
    public void TogglePreferitoAlbum(Guid id, Guid idUtente)
    {
        var existed = context.Preferitos
            .FirstOrDefault(p => p.IdUtente == idUtente && p.IdAlbum == id);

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
                IdAlbum = id
            };
            context.Preferitos.Add(newpreferito);
        }

        context.SaveChanges();
    }
    public void ModifyAlbum(Guid id, AlbumCreateDto dto)
    {
        var existingAlbum = context.Albums
            .Include(a => a.AlbumArtista)
            .Include(a => a.AlbumGeneres)
            .Include(a => a.Branos)
            .FirstOrDefault(a => a.IdAlbum == id);

        if (existingAlbum == null)
            return;

        existingAlbum.Titolo = dto.titolo;
        existingAlbum.DataUscita = dto.data_uscita;
        existingAlbum.Tipo = dto.tipo;

        context.AlbumArtista.RemoveRange(existingAlbum.AlbumArtista);

        foreach (var idArtista in dto.ids_artisti)
        {
            context.AlbumArtista.Add(new AlbumArtistum
            {
                IdAlbumArtista = Guid.NewGuid(),
                IdAlbum = id,
                IdArtista = idArtista
            });
        }

        context.AlbumGeneres.RemoveRange(existingAlbum.AlbumGeneres);

        foreach (var idGenere in dto.ids_genere)
        {
            context.AlbumGeneres.Add(new AlbumGenere
            {
                IdAlbumGenere = Guid.NewGuid(),
                IdAlbum = id,
                IdGenere = idGenere
            });
        }
        foreach (var brano in existingAlbum.Branos)
        {
            brano.IdAlbum = null;
        }

        var nuoviBrani = context.Branos
        .Where(b => dto.ids_brani.Contains(b.IdBrano));

        foreach (var brano in nuoviBrani)
        {
            brano.IdAlbum = id;
        }

        context.SaveChanges();
    }
    public void DeleteAlbum(Guid id)
    {
        var album = context.Albums.
         Include(a => a.AlbumArtista)
         .Include(a => a.AlbumGeneres)
         .Include(a => a.Branos)
         .FirstOrDefault(a => a.IdAlbum == id);

        if (album == null)
        {
            return;
        }
        context.AlbumArtista.RemoveRange(album.AlbumArtista);
        context.AlbumGeneres.RemoveRange(album.AlbumGeneres);

        foreach (var brano in album.Branos)
        {
            brano.IdAlbum = null;
        }

        context.Albums.Remove(album);
        context.SaveChanges();
    }

}