using Microsoft.AspNetCore.Http.HttpResults;
using Spotify.Models;
using Spotify.DToCreate;
using Spotify.DTo;
using Microsoft.EntityFrameworkCore;
using Spotify.ArtistaSpoti;
using Spotify.GenereSpoti;

namespace Spotify.BranoSpotiSpoti;

public class ServicesBrano
{
    private readonly AppDbContext context;
    private readonly ServicesArtista servicesArtista;
    private readonly ServicesGenere servicesGenere;
    public ServicesBrano(AppDbContext context, ServicesArtista servicesArtista, ServicesGenere servicesGenere)
    {
        this.servicesArtista = servicesArtista;
        this.servicesGenere = servicesGenere;
        this.context = context;
    }
    public BranoDto Get(Brano brano)
    {
        return new BranoDto()
        {
            id_brano = brano.IdBrano,
            titolo_brano = brano.Titolo,
            durata = brano.Durata ?? 0,
            lingua = brano.Lingua ?? "",
            traccia_numero = brano.TracciaNumero ?? 0,
            file_path = brano.Filepath ?? null,
            artista = servicesArtista.Get(brano.IdArtistaNavigation),
            genere = brano.IdGenereNavigation != null ? servicesGenere.Get(brano.IdGenereNavigation) : null
        };
    }
    public List<BranoDto> GetAllBrano()
    {
        var query = context.Branos
        .Include(a => a.IdArtistaNavigation)
        .Include(a => a.IdGenereNavigation)
        .ToList()
        .Select(brano => Get(brano))
        .ToList();
        return query;
    }

    public List<BranoDto> GetBraniPreferiti(Guid idUtente)
    {
        var result = context.Preferitos
          .Where(b => b.IdUtente == idUtente && b.IdBrano != null)
          .Include(b => b.IdBranoNavigation)
          .ThenInclude(b => b != null ? b.IdArtistaNavigation : null)
          .Include(b => b.IdBranoNavigation)
          .ThenInclude(b => b != null ? b.IdGenereNavigation : null)
          .Where(b => b.IdBranoNavigation != null)
          .Select(b => b.IdBranoNavigation!)
          .ToList()
          .Select(b => Get(b))
          .ToList();

        return result;
    }
    public List<BranoDto> GetBranoByIdArtista(Guid id)
    {
        var brano = context.Branos
        .Include(b => b.IdArtistaNavigation)
        .Include(b => b.IdGenereNavigation)
        .Where(b => b.IdArtista == id)
        .ToList()
        .Select(brano => Get(brano)).ToList();

        if (brano == null)
        {
            throw new Exception("Brano non trovato");
        }
        return brano;

    }
    public List<BranoDto> GetBranoByIdAlbum(Guid id)
    {
        var brano = context.Branos
        .Include(b => b.IdArtistaNavigation)
        .Include(b => b.IdGenereNavigation)
        .Where(b => b.IdAlbum == id)
        .ToList()
        .Select(brano => Get(brano)).ToList();

        if (brano == null)
        {
            throw new Exception("Brano non trovato");
        }
        return brano;

    }
    public BranoDto GetBranoByID(Guid id)
    {
        var brano = context.Branos
        .Include(b => b.IdArtistaNavigation)
        .Include(b => b.IdGenereNavigation)
        .FirstOrDefault(b => b.IdBrano == id);

        if (brano == null)
        {
            throw new Exception("Brano non trovato");
        }
        return Get(brano);
    }
    public void ModifyBrano(Guid id, BranoCreateDto dto)
    {
        var existingBrano = context.Branos.Find(id);
        if (existingBrano != null)
        {
            existingBrano.Titolo = dto.titolo_brano;
            existingBrano.Durata = dto.durata;
            existingBrano.Lingua = dto.lingua;
            existingBrano.TracciaNumero = dto.traccia_numero;
            existingBrano.IdArtista = dto.id_artista;
            existingBrano.IdGenere = dto.id_genere;
            context.SaveChanges();
        }
    }
    public byte[] GetFileByIdBrano(Guid id)
    {
        var filepath = context.Branos
            .Where(b => b.IdBrano == id)
            .Select(b => b.Filepath)
            .FirstOrDefault();

        if (filepath == "" || filepath == null)
        {
            throw new Exception("Brano non trovato");
        }

        string folder = Path.Combine(Directory.GetCurrentDirectory(), "MusicFiles");
        string fullPath = Path.Combine(folder, filepath);

        if (!File.Exists(fullPath))
        {
            throw new Exception("File non trovato nella cartella MusicFiles");
        }

        byte[] fileBytes = File.ReadAllBytes(fullPath);
        return fileBytes;
    }
    public void UploadOnBrano(UploadBranoDto dto, Guid id)
    {
        var existingBrano = context.Branos.Find(id);

        if (existingBrano != null)
        {
            if (dto.File == null || dto.File.Length == 0)
            {
                throw new Exception("File mancante");
            }
            string folder = Path.Combine(Directory.GetCurrentDirectory(), "MusicFiles");
            Directory.CreateDirectory(folder);
            string extension = Path.GetExtension(dto.File.FileName);
            string fileName = $"{id}{extension}";
            string fullPath = Path.Combine(folder, fileName);

            if (!File.Exists(fullPath))
            {
                using (var stream = new FileStream(fullPath, FileMode.Create))//using serve a garantire che le risorse usate vengano chiuse correttamente dopo le {} poichè il SO blocca i file quando sono in uso per evitare che vengano modificati da altri programmi contemporaneamente 
                {
                    dto.File.CopyTo(stream);
                }
                existingBrano.Filepath = fileName;
                context.SaveChanges();
            }
            else throw new Exception("File già esistente");
        }
    }
    public void TogglePreferitoBrano(Guid id, Guid idUtente)
    {
        var existed = context.Preferitos
           .FirstOrDefault(p => p.IdUtente == idUtente && p.IdBrano == id);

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
                IdBrano = id
            };
            context.Preferitos.Add(newpreferito);
        }
        context.SaveChanges();
    }
    public void DeleteBrano(Guid id)
    {
        var brano = context.Branos.FindAsync(id).Result;
        if (brano == null)
        {
            return;
        }
        context.Branos.Remove(brano);
        context.SaveChanges();
    }
    public Brano AddBrano(BranoCreateDto dto, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            throw new Exception("File mancante");
        }
        var id = Guid.NewGuid();

        string folder = Path.Combine(Directory.GetCurrentDirectory(), "MusicFiles");
        Directory.CreateDirectory(folder);//se non esiste la cartella la creo
        string extension = Path.GetExtension(file.FileName);
        string fileName = $"{id}{extension}";
        string fullPath = Path.Combine(folder, fileName);

        if (File.Exists(fullPath))
        {
            throw new Exception("File già esistente");
        }
        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            file.CopyTo(stream);
        }

        var brano = new Brano
        {
            IdBrano = id,
            Titolo = dto.titolo_brano,
            Durata = dto.durata,
            Lingua = dto.lingua,
            TracciaNumero = dto.traccia_numero,
            IdArtista = dto.id_artista,
            IdGenere = dto.id_genere,
            Filepath = fileName
        };

        context.Branos.Add(brano);
        context.SaveChanges();
        return brano;
    }

}


