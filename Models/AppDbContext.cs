using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Spotify.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Album> Albums { get; set; }

    public virtual DbSet<AlbumArtistum> AlbumArtista { get; set; }

    public virtual DbSet<AlbumGenere> AlbumGeneres { get; set; }

    public virtual DbSet<ArtistaGenere> ArtistaGeneres { get; set; }

    public virtual DbSet<Artisti> Artistis { get; set; }

    public virtual DbSet<Brano> Branos { get; set; }

    public virtual DbSet<Genere> Generes { get; set; }

    public virtual DbSet<Preferito> Preferitos { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Utente> Utentes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql("Host=127.0.0.1 ;Port=5432;Database=Spotify;Username=thomasmessina;Password=1234");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("album_pk");

            entity.ToTable("album");

            entity.Property(e => e.IdAlbum)
                .ValueGeneratedNever()
                .HasColumnName("id_album");
            entity.Property(e => e.DataUscita).HasColumnName("data_uscita");
            entity.Property(e => e.Tipo)
                .HasColumnType("character varying")
                .HasColumnName("tipo");
            entity.Property(e => e.Titolo)
                .HasColumnType("character varying")
                .HasColumnName("titolo");
        });

        modelBuilder.Entity<AlbumArtistum>(entity =>
        {
            entity.HasKey(e => e.IdAlbumArtista).HasName("album_artista_pk");

            entity.ToTable("album_artista");

            entity.Property(e => e.IdAlbumArtista)
                .ValueGeneratedNever()
                .HasColumnName("id_album_artista");
            entity.Property(e => e.IdAlbum).HasColumnName("id_album");
            entity.Property(e => e.IdArtista).HasColumnName("id_artista");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.AlbumArtista)
                .HasForeignKey(d => d.IdAlbum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("album_artista_album_fk");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.AlbumArtista)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("album_artista_artisti_fk");
        });

        modelBuilder.Entity<AlbumGenere>(entity =>
        {
            entity.HasKey(e => e.IdAlbumGenere).HasName("album_genere_pk");

            entity.ToTable("album_genere");

            entity.Property(e => e.IdAlbumGenere)
                .ValueGeneratedNever()
                .HasColumnName("id_album_genere");
            entity.Property(e => e.IdAlbum).HasColumnName("id_album");
            entity.Property(e => e.IdGenere).HasColumnName("id_genere");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.AlbumGeneres)
                .HasForeignKey(d => d.IdAlbum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("album_genere_album_fk");

            entity.HasOne(d => d.IdGenereNavigation).WithMany(p => p.AlbumGeneres)
                .HasForeignKey(d => d.IdGenere)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("album_genere_genere_fk");
        });

        modelBuilder.Entity<ArtistaGenere>(entity =>
        {
            entity.HasKey(e => e.IdArtistaGenere).HasName("artista_genere_pk");

            entity.ToTable("artista_genere");

            entity.Property(e => e.IdArtistaGenere)
                .ValueGeneratedNever()
                .HasColumnName("id_artista_genere");
            entity.Property(e => e.IdArtista).HasColumnName("id_artista");
            entity.Property(e => e.IdGenere).HasColumnName("id_genere");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.ArtistaGeneres)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("artista_genere_artisti_fk");

            entity.HasOne(d => d.IdGenereNavigation).WithMany(p => p.ArtistaGeneres)
                .HasForeignKey(d => d.IdGenere)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("artista_genere_genere_fk");
        });

        modelBuilder.Entity<Artisti>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("artisti_pk");

            entity.ToTable("artisti");

            entity.Property(e => e.IdArtista)
                .ValueGeneratedNever()
                .HasColumnName("id_artista");
            entity.Property(e => e.DataNascita).HasColumnName("data_nascita");
            entity.Property(e => e.Nazionalita)
                .HasColumnType("character varying")
                .HasColumnName("nazionalita");
            entity.Property(e => e.NomeArtista)
                .HasColumnType("character varying")
                .HasColumnName("nome_artista");
        });

        modelBuilder.Entity<Brano>(entity =>
        {
            entity.HasKey(e => e.IdBrano).HasName("brano_pk");

            entity.ToTable("brano");

            entity.Property(e => e.IdBrano)
                .ValueGeneratedNever()
                .HasColumnName("id_brano");
            entity.Property(e => e.Durata).HasColumnName("durata");
            entity.Property(e => e.Filepath)
                .HasColumnType("character varying")
                .HasColumnName("filepath");
            entity.Property(e => e.IdAlbum).HasColumnName("id_album");
            entity.Property(e => e.IdArtista).HasColumnName("id_artista");
            entity.Property(e => e.IdGenere).HasColumnName("id_genere");
            entity.Property(e => e.Lingua)
                .HasColumnType("character varying")
                .HasColumnName("lingua");
            entity.Property(e => e.Titolo)
                .HasColumnType("character varying")
                .HasColumnName("titolo");
            entity.Property(e => e.TracciaNumero).HasColumnName("traccia_numero");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Branos)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("brano_album_fk");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Branos)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("brano_artisti_fk");

            entity.HasOne(d => d.IdGenereNavigation).WithMany(p => p.Branos)
                .HasForeignKey(d => d.IdGenere)
                .HasConstraintName("brano_genere_fk");
        });

        modelBuilder.Entity<Genere>(entity =>
        {
            entity.HasKey(e => e.IdGenere).HasName("genere_pk");

            entity.ToTable("genere");

            entity.Property(e => e.IdGenere)
                .ValueGeneratedNever()
                .HasColumnName("id_genere");
            entity.Property(e => e.NomeGenere)
                .HasColumnType("character varying")
                .HasColumnName("nome_genere");
        });

        modelBuilder.Entity<Preferito>(entity =>
        {
            entity.HasKey(e => e.IdPreferito).HasName("utente_brano_pk");

            entity.ToTable("preferito");

            entity.Property(e => e.IdPreferito)
                .ValueGeneratedNever()
                .HasColumnName("id_preferito");
            entity.Property(e => e.IdAlbum).HasColumnName("id_album");
            entity.Property(e => e.IdArtista).HasColumnName("id_artista");
            entity.Property(e => e.IdBrano).HasColumnName("id_brano");
            entity.Property(e => e.IdGenere).HasColumnName("id_genere");
            entity.Property(e => e.IdUtente).HasColumnName("id_utente");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Preferitos)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("preferito_album_fk");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Preferitos)
                .HasForeignKey(d => d.IdArtista)
                .HasConstraintName("preferito_artisti_fk");

            entity.HasOne(d => d.IdBranoNavigation).WithMany(p => p.Preferitos)
                .HasForeignKey(d => d.IdBrano)
                .HasConstraintName("preferito_brano_fk");

            entity.HasOne(d => d.IdGenereNavigation).WithMany(p => p.Preferitos)
                .HasForeignKey(d => d.IdGenere)
                .HasConstraintName("preferito_genere_fk");

            entity.HasOne(d => d.IdUtenteNavigation).WithMany(p => p.Preferitos)
                .HasForeignKey(d => d.IdUtente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("preferito_utente_fk");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.IdToken).HasName("refresh_token_pk");

            entity.ToTable("refresh_token");

            entity.Property(e => e.IdToken)
                .ValueGeneratedNever()
                .HasColumnName("id_token");
            entity.Property(e => e.DataCreazione).HasColumnName("data_creazione");
            entity.Property(e => e.DataScadenza).HasColumnName("data_scadenza");
            entity.Property(e => e.IdUtente).HasColumnName("id_utente");
            entity.Property(e => e.Revocato).HasColumnName("revocato");
            entity.Property(e => e.Token)
                .HasColumnType("character varying")
                .HasColumnName("token");

            entity.HasOne(d => d.IdUtenteNavigation).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.IdUtente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("refresh_token_utente_fk");
        });

        modelBuilder.Entity<Utente>(entity =>
        {
            entity.HasKey(e => e.IdUtente).HasName("utente_pk");

            entity.ToTable("utente");

            entity.HasIndex(e => e.Username, "utente_unique").IsUnique();

            entity.Property(e => e.IdUtente)
                .ValueGeneratedNever()
                .HasColumnName("id_utente");
            entity.Property(e => e.Password)
                .HasColumnType("character varying")
                .HasColumnName("password");
            entity.Property(e => e.Tipo)
                .HasColumnType("character varying")
                .HasColumnName("tipo");
            entity.Property(e => e.Username)
                .HasColumnType("character varying")
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
