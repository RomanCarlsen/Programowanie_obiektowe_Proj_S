using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class PojazdService : IPojazdService
{
    private readonly AppDbContext _db;

    public PojazdService(AppDbContext db) => _db = db;

    public Pojazd DodajPojazd(CreatePojazdDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.NumerRejestracyjny))
            throw new ArgumentException("Numer rejestracyjny jest wymagany.");

        var kurier = dto.PrzypisanyKurierId.HasValue
            ? _db.Uzytkownicy.FirstOrDefault(u => u.Id == dto.PrzypisanyKurierId.Value && u.Rola == RolaUzytkownika.Kurier)
            : null;

        if (dto.PrzypisanyKurierId.HasValue && kurier is null)
            throw new InvalidOperationException("Nie znaleziono kuriera o podanym ID.");

        var p = new Pojazd
        {
            Typ = dto.Typ,
            NumerRejestracyjny = dto.NumerRejestracyjny.Trim().ToUpperInvariant(),
            PrzypisanyKurierId = kurier?.Id,
            PrzypisanyKurier = kurier
        };

        _db.Pojazdy.Add(p);
        _db.SaveChanges();
        return p;
    }

    public void PrzypiszKuriera(int pojazdId, int kurierId)
    {
        var pojazd = _db.Pojazdy.FirstOrDefault(p => p.IdPojazdu == pojazdId)
            ?? throw new InvalidOperationException("Nie znaleziono pojazdu.");

        var kurier = _db.Uzytkownicy.FirstOrDefault(u => u.Id == kurierId && u.Rola == RolaUzytkownika.Kurier)
            ?? throw new InvalidOperationException("Nie znaleziono kuriera o podanym ID.");

        pojazd.PrzypisanyKurierId = kurier.Id;
        pojazd.PrzypisanyKurier = kurier;
        _db.SaveChanges();
    }

    public IReadOnlyList<Pojazd> PobierzWszystkie() =>
        _db.Pojazdy.ToList();
}