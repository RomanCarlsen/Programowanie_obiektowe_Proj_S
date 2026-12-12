using Project.Enums;
using Project.Model;

namespace Project.DAL;

public class DataStore
{
    private int _nextUzytkownikId = 1;
    private int _nextPaczkaId = 1;
    private int _nextPojazdId = 1;
    private int _nextStrefaId = 1;
    private int _nextWiadomoscId = 1;

    public List<Uzytkownik> Uzytkownicy { get; } = [];
    public List<Paczka> Paczki { get; } = [];
    public List<Pojazd> Pojazdy { get; } = [];
    public List<StrefaDostaw> StrefyDostaw { get; } = [];
    public List<Wiadomosc> Wiadomosci { get; } = [];

    public DataStore()
    {
        SeedData();
    }

    public int GetNextUzytkownikId() => _nextUzytkownikId++;
    public int GetNextPaczkaId() => _nextPaczkaId++;
    public int GetNextPojazdId() => _nextPojazdId++;
    public int GetNextStrefaId() => _nextStrefaId++;
    public int GetNextWiadomoscId() => _nextWiadomoscId++;

    private void SeedData()
    {
        var pracownik = new Uzytkownik
        {
            Id = GetNextUzytkownikId(),
            ImieNazwisko = "Jan Kowalski",
            NumerTelefonu = "+48500100200",
            Rola = RolaUzytkownika.Pracownik
        };

        var kurier = new Uzytkownik
        {
            Id = GetNextUzytkownikId(),
            ImieNazwisko = "Marek Nowak",
            NumerTelefonu = "+48500100300",
            Rola = RolaUzytkownika.Kurier
        };

        var klient = new Uzytkownik
        {
            Id = GetNextUzytkownikId(),
            ImieNazwisko = "Anna Zielinska",
            NumerTelefonu = "+48500100400",
            Rola = RolaUzytkownika.Klient
        };

        Uzytkownicy.AddRange([pracownik, kurier, klient]);

        var strefaCentrum = new StrefaDostaw
        {
            Id = GetNextStrefaId(),
            NazwaStrefy = "Centrum",
            Granice = "Ul. Dekabrystow - Aleja Najświętszej Maryi Panny",
            StawkaZaKm = 2.50m
        };

        var strefaPoludnie = new StrefaDostaw
        {
            Id = GetNextStrefaId(),
            NazwaStrefy = "Poludnie",
            Granice = "Rakow - Rakow Dworzec",
            StawkaZaKm = 3.20m
        };

        StrefyDostaw.AddRange([strefaCentrum, strefaPoludnie]);

        var pojazd = new Pojazd
        {
            IdPojazdu = GetNextPojazdId(),
            Typ = TypPojazdu.Dostawczy,
            NumerRejestracyjny = "SCZ 4821K",
            PrzypisanyKurierId = kurier.Id,
            PrzypisanyKurier = kurier
        };

        Pojazdy.Add(pojazd);

        var paczka = new Paczka
        {
            IdPaczki = GetNextPaczkaId(),
            Waga = 3.5,
            Wymiary = "30x20x15 cm",
            AdresNadawcy = "ul. Dekabrystow 26/30, Czestochowa",
            AdresOdbiorcy = "ul. Wolnosci 12, Czestochowa",
            DataGodzina = DateTime.Now,
            Status = StatusPaczki.Nadana,
            Cena = 24.50m,
            Oplacone = true,
            KlientId = klient.Id,
            Klient = klient,
            StrefaDostawId = strefaCentrum.Id,
            StrefaDostaw = strefaCentrum,
            PojazdId = pojazd.IdPojazdu,
            Pojazd = pojazd
        };

        Paczki.Add(paczka);

        Wiadomosci.Add(new Wiadomosc
        {
            Id = GetNextWiadomoscId(),
            Nadawca = klient.ImieNazwisko,
            Odbiorca = kurier.ImieNazwisko,
            Tekst = "Dzien dobry, paczka jest gotowa do odbioru.",
            GodzinaWyslania = DateTime.Now
        });
    }
}