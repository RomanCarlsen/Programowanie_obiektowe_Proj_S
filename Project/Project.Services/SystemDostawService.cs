using System.Text;
using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Extensions;
using Project.Model;

namespace Project.Services;

public class SystemDostawService
{
    private readonly DataStore _store;
    private decimal _stawkaBazowa = 10.00m;
    private decimal _stawkaZaKg = 2.50m;

    public SystemDostawService(DataStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public decimal StawkaBazowa => _stawkaBazowa;
    public decimal StawkaZaKg => _stawkaZaKg;


    public Uzytkownik DodajPracownika(CreateUzytkownikDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.ImieNazwisko))
            throw new ArgumentException("Imie i nazwisko jest wymagane.");

        var pracownik = new Uzytkownik
        {
            Id = _store.GetNextUzytkownikId(),
            ImieNazwisko = dto.ImieNazwisko.Trim(),
            NumerTelefonu = dto.NumerTelefonu.Trim(),
            Rola = dto.Rola == RolaUzytkownika.Klient ? RolaUzytkownika.Pracownik : dto.Rola
        };

        _store.Uzytkownicy.Add(pracownik);
        return pracownik;
    }

    public Pojazd DodajPojazd(CreatePojazdDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (string.IsNullOrWhiteSpace(dto.NumerRejestracyjny))
            throw new ArgumentException("Numer rejestracyjny jest wymagany.");

        var kurier = dto.PrzypisanyKurierId.HasValue
            ? _store.Uzytkownicy.FirstOrDefault(u => u.Id == dto.PrzypisanyKurierId.Value)
            : null;

        var pojazd = new Pojazd
        {
            IdPojazdu = _store.GetNextPojazdId(),
            Typ = dto.Typ,
            NumerRejestracyjny = dto.NumerRejestracyjny.Trim().ToUpperInvariant(),
            PrzypisanyKurierId = kurier?.Id,
            PrzypisanyKurier = kurier
        };

        _store.Pojazdy.Add(pojazd);
        return pojazd;
    }

    public void UstawCennik(decimal stawkaBazowa, decimal stawkaZaKg)
    {
        if (stawkaBazowa < 0 || stawkaZaKg < 0)
            throw new ArgumentOutOfRangeException("Stawki cennika nie moga byc ujemne.");

        _stawkaBazowa = stawkaBazowa;
        _stawkaZaKg = stawkaZaKg;
    }


    public Paczka StworzZamowienie(CreatePaczkaDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Waga <= 0)
            throw new ArgumentException("Waga paczki musi byc wieksza od zera.");

        if (string.IsNullOrWhiteSpace(dto.AdresNadawcy) || string.IsNullOrWhiteSpace(dto.AdresOdbiorcy))
            throw new ArgumentException("Adres nadawcy i odbiorcy sa wymagane.");

        var klient = dto.KlientId.HasValue
            ? _store.Uzytkownicy.FirstOrDefault(u => u.Id == dto.KlientId.Value)
            : null;

        var strefa = dto.StrefaDostawId.HasValue
            ? _store.StrefyDostaw.FirstOrDefault(s => s.Id == dto.StrefaDostawId.Value)
            : _store.StrefyDostaw.FirstOrDefault();

        decimal doplataStrefowa = strefa?.StawkaZaKm ?? 0m;
        decimal cena = Math.Round(_stawkaBazowa + ((decimal)dto.Waga * _stawkaZaKg) + doplataStrefowa, 2);

        var paczka = new Paczka
        {
            IdPaczki = _store.GetNextPaczkaId(),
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

        _store.Paczki.Add(paczka);
        return paczka;
    }

    public StatusPaczki? SprawdzStatus(int idPaczki)
    {
        return _store.Paczki.FirstOrDefault(p => p.IdPaczki == idPaczki)?.Status;
    }


    public bool PotwierdzOdbior(int idPaczki, bool oplacone = true)
    {
        var paczka = _store.Paczki.FirstOrDefault(p => p.IdPaczki == idPaczki);
        if (paczka is null)
            return false;

        paczka.Status = StatusPaczki.Dostarczona;
        if (oplacone)
            paczka.Oplacone = true;

        paczka.DataGodzina = DateTime.Now;
        return true;
    }

    public List<Paczka> OptymalizujTrase(int? strefaId = null)
    {
        var query = _store.Paczki
            .Where(p => p.Status != StatusPaczki.Dostarczona && p.Status != StatusPaczki.Anulowana);

        if (strefaId.HasValue)
            query = query.Where(p => p.StrefaDostawId == strefaId.Value);

        return query
            .OrderBy(p => p.StrefaDostawId ?? int.MaxValue)
            .ThenBy(p => p.AdresOdbiorcy)
            .ThenBy(p => p.Waga)
            .ToList();
    }

    public string GenerujRaport()
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== RAPORT SYSTEMU DOSTAW ===");
        sb.AppendLine($"Data: {DateTime.Now:yyyy-MM-dd HH:mm}");
        sb.AppendLine($"Cennik: baza {_stawkaBazowa.FormatCena()}, za kg {_stawkaZaKg.FormatCena()}");
        sb.AppendLine($"Liczba uzytkownikow: {_store.Uzytkownicy.Count}");
        sb.AppendLine($"Liczba pojazdow: {_store.Pojazdy.Count}");
        sb.AppendLine($"Liczba stref dostaw: {_store.StrefyDostaw.Count}");
        sb.AppendLine($"Liczba paczek: {_store.Paczki.Count}");

        decimal sumaPrzychodow = _store.Paczki.Where(p => p.Oplacone).Sum(p => p.Cena);
        sb.AppendLine($"Suma oplaconych zamowien: {sumaPrzychodow.FormatCena()}");
        sb.AppendLine("--- Lista paczek ---");

        foreach (var p in _store.Paczki)
        {
            sb.AppendLine(
                $"#{p.IdPaczki} | {p.AdresNadawcy} -> {p.AdresOdbiorcy} | " +
                $"{p.Waga} kg | {p.Cena.FormatCena()} | Oplacone: {p.Oplacone.FormatOplacone()} | " +
                $"Status: {p.Status.ToPolishLabel()}");
        }

        return sb.ToString();
    }


    public Wiadomosc WyslijWiadomosc(SendWiadomoscDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var wiadomosc = new Wiadomosc
        {
            Id = _store.GetNextWiadomoscId(),
            Nadawca = string.IsNullOrWhiteSpace(dto.Nadawca) ? "System" : dto.Nadawca.Trim(),
            Odbiorca = string.IsNullOrWhiteSpace(dto.Odbiorca) ? "Wszyscy" : dto.Odbiorca.Trim(),
            Tekst = dto.Tekst.Trim(),
            GodzinaWyslania = DateTime.Now
        };

        _store.Wiadomosci.Add(wiadomosc);
        return wiadomosc;
    }

    public IReadOnlyList<Paczka> PobierzWszystkiePaczki() => _store.Paczki;
    public IReadOnlyList<Uzytkownik> PobierzWszystkichUzytkownikow() => _store.Uzytkownicy;
    public IReadOnlyList<Pojazd> PobierzWszystkiePojazdy() => _store.Pojazdy;
    public IReadOnlyList<StrefaDostaw> PobierzStrefyDostaw() => _store.StrefyDostaw;
    public IReadOnlyList<Wiadomosc> PobierzWiadomosci() => _store.Wiadomosci;
}