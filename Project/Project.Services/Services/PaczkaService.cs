using System.Text;
using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Extensions;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class PaczkaService : IPaczkaService
{
    private readonly AppDbContext _db;
    private readonly IStrefaDostawService _strefaService;

    public PaczkaService(AppDbContext db, IStrefaDostawService strefaService)
    {
        _db = db;
        _strefaService = strefaService;
    }

    public Paczka StworzZamowienie(CreatePaczkaDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.Waga <= 0)
            throw new ArgumentException("Waga paczki musi być większa od zera.");
        if (string.IsNullOrWhiteSpace(dto.AdresNadawcy) || string.IsNullOrWhiteSpace(dto.AdresOdbiorcy))
            throw new ArgumentException("Adres nadawcy i odbiorcy są wymagane.");

        var klient = dto.KlientId.HasValue
            ? _db.Uzytkownicy.FirstOrDefault(u => u.Id == dto.KlientId.Value)
            : null;

        var strefa = dto.StrefaDostawId.HasValue
            ? _db.StrefyDostaw.FirstOrDefault(s => s.Id == dto.StrefaDostawId.Value)
            : _db.StrefyDostaw.FirstOrDefault();

        decimal doplataStrefowa = strefa?.StawkaZaKm ?? 0m;
        decimal cena = Math.Round(_strefaService.StawkaBazowa + ((decimal)dto.Waga * _strefaService.StawkaZaKg) + doplataStrefowa, 2);

        var paczka = new Paczka
        {
            Waga = dto.Waga,
            Wymiary = string.IsNullOrWhiteSpace(dto.Wymiary) ? "Standard" : dto.Wymiary.Trim(),
            AdresNadawcy = dto.AdresNadawcy.Trim(),
            AdresOdbiorcy = dto.AdresOdbiorcy.Trim(),
            DataGodzina = DateTime.Now,
            Status = StatusPaczki.Nadana,
            Cena = cena,
            Oplacone = false,
            KlientId = klient?.Id,
            Klient = klient,
            StrefaDostawId = strefa?.Id,
            StrefaDostaw = strefa
        };

        _db.Paczki.Add(paczka);
        _db.SaveChanges();
        return paczka;
    }

    public StatusPaczki? SprawdzStatus(int idPaczki) =>
        _db.Paczki.FirstOrDefault(p => p.IdPaczki == idPaczki)?.Status;

    public void PrzypiszPojazd(int idPaczki, int pojazdId)
    {
        var paczka = _db.Paczki.FirstOrDefault(p => p.IdPaczki == idPaczki)
            ?? throw new InvalidOperationException("Nie znaleziono paczki.");

        if (paczka.Status is StatusPaczki.Dostarczona or StatusPaczki.Anulowana)
            throw new InvalidOperationException("Nie można przypisać pojazdu do zakończonej paczki.");

        var pojazd = _db.Pojazdy.FirstOrDefault(v => v.IdPojazdu == pojazdId)
            ?? throw new InvalidOperationException("Nie znaleziono pojazdu.");

        paczka.PojazdId = pojazd.IdPojazdu;
        paczka.Pojazd = pojazd;
        paczka.Status = StatusPaczki.WDrodze;
        _db.SaveChanges();
    }

    public void ZmienStatus(int idPaczki, StatusPaczki nowyStatus)
    {
        var paczka = _db.Paczki.FirstOrDefault(p => p.IdPaczki == idPaczki)
            ?? throw new InvalidOperationException("Nie znaleziono paczki.");

        if (paczka.Status == StatusPaczki.Dostarczona)
            throw new InvalidOperationException("Paczka została już dostarczona.");

        paczka.Status = nowyStatus;
        paczka.DataGodzina = DateTime.Now;
        _db.SaveChanges();
    }

    public bool PotwierdzOdbior(int idPaczki, bool oplacone = true)
    {
        var paczka = _db.Paczki.FirstOrDefault(p => p.IdPaczki == idPaczki)
            ?? throw new InvalidOperationException("Nie znaleziono paczki.");

        if (paczka.Status == StatusPaczki.Dostarczona)
            throw new InvalidOperationException("Odbiór tej paczki został już potwierdzony.");
        if (paczka.Status == StatusPaczki.Anulowana)
            throw new InvalidOperationException("Nie można potwierdzić odbioru anulowanej paczki.");

        paczka.Status = StatusPaczki.Dostarczona;
        if (oplacone) paczka.Oplacone = true;
        paczka.DataGodzina = DateTime.Now;
        _db.SaveChanges();
        return true;
    }

    public List<Paczka> OptymalizujTrase(int? strefaId = null)
    {
        var query = _db.Paczki
            .Where(p => p.Status != StatusPaczki.Dostarczona && p.Status != StatusPaczki.Anulowana);

        if (strefaId.HasValue)
            query = query.Where(p => p.StrefaDostawId == strefaId.Value);

        return query
            .OrderBy(p => p.StrefaDostawId ?? int.MaxValue)
            .ThenByDescending(p => p.Oplacone)
            .ThenBy(p => p.AdresOdbiorcy)
            .ToList();
    }

    public string GenerujRaport()
    {
        var paczki = _db.Paczki.ToList();
        var sb = new StringBuilder();
        sb.AppendLine("=== RAPORT SYSTEMU DOSTAW ===");
        sb.AppendLine($"Data wygenerowania: {DateTime.Now:yyyy-MM-dd HH:mm}");
        sb.AppendLine($"Cennik: baza {_strefaService.StawkaBazowa.FormatCena()}, za kg {_strefaService.StawkaZaKg.FormatCena()}");
        sb.AppendLine($"Wszystkie paczki: {paczki.Count}");
        sb.AppendLine($"Przychód (opłacone): {paczki.Where(p => p.Oplacone).Sum(p => p.Cena).FormatCena()}");

        sb.AppendLine("--- Statystyka według statusu (LINQ GroupBy) ---");
        var grupy = paczki
            .GroupBy(p => p.Status)
            .Select(g => new
            {
                Status = g.Key,
                Ilosc = g.Count(),
                Suma = g.Sum(p => p.Cena)
            });

        foreach (var g in grupy)
        {
            sb.AppendLine($"  {g.Status.ToPolishLabel()}: {g.Ilosc} szt. | Suma: {g.Suma.FormatCena()}");
        }

        sb.AppendLine(new string('-', 50));

        foreach (var p in paczki)
            sb.AppendLine($"#{p.IdPaczki} | {p.AdresNadawcy} -> {p.AdresOdbiorcy} | {p.Waga} kg | {p.Cena.FormatCena()} | Opł.: {p.Oplacone.FormatOplacone()} | {p.Status.ToPolishLabel()}");

        return sb.ToString();
    }

    public IReadOnlyList<Paczka> PobierzWszystkie() =>
        _db.Paczki.ToList();
}