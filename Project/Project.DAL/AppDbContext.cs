using Microsoft.EntityFrameworkCore;
using Project.Enums;
using Project.Model;

namespace Project.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Osoba> Osoby => Set<Osoba>();
    public DbSet<Uzytkownik> Uzytkownicy => Set<Uzytkownik>();
    public DbSet<Paczka> Paczki => Set<Paczka>();
    public DbSet<Pojazd> Pojazdy => Set<Pojazd>();
    public DbSet<StrefaDostaw> StrefyDostaw => Set<StrefaDostaw>();
    public DbSet<Wiadomosc> Wiadomosci => Set<Wiadomosc>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Osoba>()
            .HasKey(o => o.Id);

        modelBuilder.Entity<Uzytkownik>()
            .HasBaseType<Osoba>();

        modelBuilder.Entity<Paczka>()
            .HasKey(p => p.IdPaczki);

        modelBuilder.Entity<Pojazd>()
            .HasKey(v => v.IdPojazdu);

        modelBuilder.Entity<StrefaDostaw>().HasData(
            new StrefaDostaw
            {
                Id = 1,
                NazwaStrefy = "Centrum",
                Granice = "Ul. Dekabrystow - Aleja NMP",
                StawkaZaKm = 2.50m
            },
            new StrefaDostaw
            {
                Id = 2,
                NazwaStrefy = "Poludnie",
                Granice = "Rakow - Rakow Dworzec",
                StawkaZaKm = 3.20m
            }
        );

        modelBuilder.Entity<Uzytkownik>().HasData(
            new Uzytkownik
            {
                Id = 1,
                ImieNazwisko = "Jan Kowalski",
                NumerTelefonu = "+48500100200",
                Rola = RolaUzytkownika.Pracownik
            },
            new Uzytkownik
            {
                Id = 2,
                ImieNazwisko = "Marek Nowak",
                NumerTelefonu = "+48500100300",
                Rola = RolaUzytkownika.Kurier
            },
            new Uzytkownik
            {
                Id = 3,
                ImieNazwisko = "Anna Zielinska",
                NumerTelefonu = "+48500100400",
                Rola = RolaUzytkownika.Klient
            }
        );
    }
}