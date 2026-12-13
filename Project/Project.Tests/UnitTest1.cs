using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Services.Interfaces;
using Project.Services.Services;

namespace Project.Tests;

public class UnitTest1
{
    private AppDbContext _db = null!;
    private IStrefaDostawService _strefaService = null!;
    private IPaczkaService _paczkaService = null!;

    [SetUp]
    public void Setup()
    {
        // Окрема база в пам'яті на кожен тест, щоб тести не заважали один одному
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();

        _strefaService = new StrefaDostawService(_db);
        _paczkaService = new PaczkaService(_db, _strefaService);
    }

    [TearDown]
    public void TearDown()
    {
        _db.Dispose();
    }

    [Test]
    public void StworzZamowienie_PowinienObliczycCeneIUstawicStatusNadana()
    {
        var paczka = _paczkaService.StworzZamowienie(new CreatePaczkaDto
        {
            Waga = 2.0,
            Wymiary = "30x20x15",
            AdresNadawcy = "ul. Dekabrystow 26/30",
            AdresOdbiorcy = "ul. Wolnosci 12",
            StrefaDostawId = 1
        });

        // 10.00 (baza) + 2 * 2.50 (waga) + 2.50 (strefa 1) = 17.50
        Assert.That(paczka.Cena, Is.EqualTo(17.50m));
        Assert.That(paczka.Status, Is.EqualTo(StatusPaczki.Nadana));
    }

    [Test]
    public void PotwierdzOdbior_PowinienZmienicStatusNaDostarczonaIOplacic()
    {
        var paczka = _paczkaService.StworzZamowienie(new CreatePaczkaDto
        {
            Waga = 1.0,
            AdresNadawcy = "A",
            AdresOdbiorcy = "B"
        });

        var wynik = _paczkaService.PotwierdzOdbior(paczka.IdPaczki);

        Assert.That(wynik, Is.True);
        Assert.That(paczka.Status, Is.EqualTo(StatusPaczki.Dostarczona));
        Assert.That(paczka.Oplacone, Is.True);
    }

    [Test]
    public void GenerujRaport_PowinienZawieracNaglowekIStatystyke()
    {
        _paczkaService.StworzZamowienie(new CreatePaczkaDto
        {
            Waga = 1.5,
            AdresNadawcy = "Nadawca 1",
            AdresOdbiorcy = "Odbiorca 1"
        });

        var raport = _paczkaService.GenerujRaport();

        Assert.That(raport, Does.Contain("RAPORT SYSTEMU DOSTAW"));
        Assert.That(raport, Does.Contain("LINQ GroupBy"));
    }
}