using System.Globalization;
using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Extensions;
using Project.Model;
using Project.Services;

namespace Project.Console;

internal class Program
{
    static void Main(string[] args)
    {
        System.Console.OutputEncoding = System.Text.Encoding.UTF8;
        System.Console.InputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        var store = new DataStore();
        var service = new SystemDostawService(store);

        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== SYSTEM ZARZADZANIA DOSTAWAMI ===");
            System.Console.WriteLine("1. Pracownik (dodaj pracownika, dodaj pojazd, ustaw cennik)");
            System.Console.WriteLine("2. Kurier (optymalizuj trase, potwierdz odbior, generuj raport)");
            System.Console.WriteLine("3. Klient (stworz zamowienie, sprawdz status, lista paczek)");
            System.Console.WriteLine("4. Wiadomosci (wyslij / zobacz wiadomosci)");
            System.Console.WriteLine("0. Wyjscie");
            System.Console.Write("Wybierz opcje: ");

            var choice = System.Console.ReadLine()?.Trim();
            if (choice == "0")
                break;

            try
            {
                switch (choice)
                {
                    case "1":
                        MenuPracownik(service);
                        break;
                    case "2":
                        MenuKurier(service);
                        break;
                    case "3":
                        MenuKlient(service);
                        break;
                    case "4":
                        MenuWiadomosci(service);
                        break;
                    default:
                        System.Console.WriteLine("Nieprawidlowy wybor.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Blad: {ex.Message}");
                Pause();
            }
        }
    }

    private static void MenuPracownik(SystemDostawService service)
    {
        System.Console.Clear();
        System.Console.WriteLine("--- MENU PRACOWNIKA ---");
        System.Console.WriteLine("1. Dodaj pracownika");
        System.Console.WriteLine("2. Dodaj pojazd");
        System.Console.WriteLine("3. Ustaw cennik");
        System.Console.WriteLine("4. Pokaz uzytkownikow i pojazdy");
        System.Console.Write("Wybierz: ");

        switch (System.Console.ReadLine()?.Trim())
        {
            case "1":
                System.Console.Write("Imie i nazwisko: ");
                var imie = System.Console.ReadLine() ?? string.Empty;
                System.Console.Write("Numer telefonu: ");
                var tel = System.Console.ReadLine() ?? string.Empty;
                System.Console.Write("Rola (2 - Kurier, 3 - Pracownik): ");
                var rola = int.TryParse(System.Console.ReadLine(), out int r) && Enum.IsDefined(typeof(RolaUzytkownika), r)
                    ? (RolaUzytkownika)r
                    : RolaUzytkownika.Pracownik;

                var u = service.DodajPracownika(new CreateUzytkownikDto
                {
                    ImieNazwisko = imie,
                    NumerTelefonu = tel,
                    Rola = rola
                });
                System.Console.WriteLine($"Dodano uzytkownika #{u.Id}: {u.ImieNazwisko} ({u.Rola})");
                break;

            case "2":
                System.Console.WriteLine("Typ pojazdu: 1 - Samochod osobowy, 2 - Dostawczy, 3 - Motocykl, 4 - Rower");
                System.Console.Write("Wybierz typ: ");
                var typ = int.TryParse(System.Console.ReadLine(), out int t) && Enum.IsDefined(typeof(TypPojazdu), t)
                    ? (TypPojazdu)t
                    : TypPojazdu.Dostawczy;

                System.Console.Write("Numer rejestracyjny: ");
                var nr = System.Console.ReadLine() ?? string.Empty;

                System.Console.Write("ID przypisanego kuriera (lub Enter jesli brak): ");
                int? kurierId = int.TryParse(System.Console.ReadLine(), out int kId) ? kId : null;

                var p = service.DodajPojazd(new CreatePojazdDto
                {
                    Typ = typ,
                    NumerRejestracyjny = nr,
                    PrzypisanyKurierId = kurierId
                });
                System.Console.WriteLine($"Dodano pojazd #{p.IdPojazdu}: {p.NumerRejestracyjny} ({p.Typ})");
                break;

            case "3":
                System.Console.Write("Nowa stawka bazowa (np. 12.00): ");
                decimal baza = decimal.Parse(System.Console.ReadLine() ?? "0");
                System.Console.Write("Nowa stawka za kg (np. 3.00): ");
                decimal zaKg = decimal.Parse(System.Console.ReadLine() ?? "0");

                service.UstawCennik(baza, zaKg);
                System.Console.WriteLine($"Zaktualizowano cennik: baza {service.StawkaBazowa.FormatCena()}, za kg {service.StawkaZaKg.FormatCena()}");
                break;

            case "4":
                System.Console.WriteLine("Uzytkownicy:");
                foreach (var item in service.PobierzWszystkichUzytkownikow())
                    System.Console.WriteLine($"  #{item.Id} | {item.ImieNazwisko} | {item.NumerTelefonu} | {item.Rola}");

                System.Console.WriteLine("Pojazdy:");
                foreach (var v in service.PobierzWszystkiePojazdy())
                    System.Console.WriteLine($"  #{v.IdPojazdu} | {v.NumerRejestracyjny} | {v.Typ} | Kurier: {v.PrzypisanyKurier?.ImieNazwisko ?? "brak"}");
                break;
        }

        Pause();
    }

    private static void MenuKurier(SystemDostawService service)
    {
        System.Console.Clear();
        System.Console.WriteLine("--- MENU KURIERA ---");
        System.Console.WriteLine("1. Optymalizuj trase");
        System.Console.WriteLine("2. Potwierdz odbior paczki");
        System.Console.WriteLine("3. Generuj raport");
        System.Console.Write("Wybierz: ");

        switch (System.Console.ReadLine()?.Trim())
        {
            case "1":
                var trasa = service.OptymalizujTrase();
                System.Console.WriteLine("Zoptymalizowana kolejnosc dostaw:");
                int step = 1;
                foreach (var paczka in trasa)
                {
                    System.Console.WriteLine($"  {step++}. Paczka #{paczka.IdPaczki} -> {paczka.AdresOdbiorcy} (Strefa: {paczka.StrefaDostaw?.NazwaStrefy ?? "Brak"}, Waga: {paczka.Waga} kg)");
                }
                break;

            case "2":
                System.Console.Write("Podaj ID paczki: ");
                if (int.TryParse(System.Console.ReadLine(), out int id))
                {
                    bool ok = service.PotwierdzOdbior(id, oplacone: true);
                    System.Console.WriteLine(ok ? $"Potwierdzono odbior paczki #{id}." : $"Nie znaleziono paczki #{id}.");
                }
                break;

            case "3":
                System.Console.WriteLine(service.GenerujRaport());
                break;
        }

        Pause();
    }

    private static void MenuKlient(SystemDostawService service)
    {
        System.Console.Clear();
        System.Console.WriteLine("--- MENU KLIENTA ---");
        System.Console.WriteLine("1. Stworz zamowienie");
        System.Console.WriteLine("2. Sprawdz status paczki");
        System.Console.WriteLine("3. Pokaz wszystkie paczki");
        System.Console.Write("Wybierz: ");

        switch (System.Console.ReadLine()?.Trim())
        {
            case "1":
                System.Console.Write("Waga (kg, np. 2.5): ");
                double waga = double.Parse(System.Console.ReadLine() ?? "1");
                System.Console.Write("Wymiary (np. 20x20x20 cm): ");
                var wymiary = System.Console.ReadLine() ?? "Standard";
                System.Console.Write("Adres nadawcy: ");
                var nadawca = System.Console.ReadLine() ?? string.Empty;
                System.Console.Write("Adres odbiorcy: ");
                var odbiorca = System.Console.ReadLine() ?? string.Empty;

                System.Console.WriteLine("Dostepne strefy dostaw:");
                foreach (var s in service.PobierzStrefyDostaw())
                    System.Console.WriteLine($"  {s.Id}. {s.NazwaStrefy} ({s.Granice}) - +{s.StawkaZaKm.FormatCena()}");

                System.Console.Write("Wybierz ID strefy: ");
                int? strefaId = int.TryParse(System.Console.ReadLine(), out int sId) ? sId : null;

                var utworzona = service.StworzZamowienie(new CreatePaczkaDto
                {
                    Waga = waga,
                    Wymiary = wymiary,
                    AdresNadawcy = nadawca,
                    AdresOdbiorcy = odbiorca,
                    KlientId = 3,
                    StrefaDostawId = strefaId
                });

                System.Console.WriteLine($"Utworzono paczke #{utworzona.IdPaczki}, cena: {utworzona.Cena.FormatCena()}, status: {utworzona.Status.ToPolishLabel()}");
                break;

            case "2":
                System.Console.Write("Podaj ID paczki: ");
                if (int.TryParse(System.Console.ReadLine(), out int id))
                {
                    var status = service.SprawdzStatus(id);
                    System.Console.WriteLine(status.HasValue
                        ? $"Status paczki #{id}: {status.Value.ToPolishLabel()}"
                        : $"Nie znaleziono paczki #{id}.");
                }
                break;

            case "3":
                foreach (var p in service.PobierzWszystkiePaczki())
                {
                    System.Console.WriteLine($"#{p.IdPaczki} | {p.AdresNadawcy} -> {p.AdresOdbiorcy} | {p.Cena.FormatCena()} | {p.Status.ToPolishLabel()}");
                }
                break;
        }

        Pause();
    }

    private static void MenuWiadomosci(SystemDostawService service)
    {
        System.Console.Clear();
        System.Console.WriteLine("--- WIADOMOSCI ---");
        System.Console.WriteLine("1. Wyslij wiadomosc");
        System.Console.WriteLine("2. Pokaz wiadomosci");
        System.Console.Write("Wybierz: ");

        switch (System.Console.ReadLine()?.Trim())
        {
            case "1":
                System.Console.Write("Nadawca: ");
                var nad = System.Console.ReadLine() ?? "Klient";
                System.Console.Write("Odbiorca: ");
                var odb = System.Console.ReadLine() ?? "Kurier";
                System.Console.Write("Tresc wiadomosci: ");
                var tekst = System.Console.ReadLine() ?? string.Empty;

                var w = service.WyslijWiadomosc(new SendWiadomoscDto
                {
                    Nadawca = nad,
                    Odbiorca = odb,
                    Tekst = tekst
                });
                System.Console.WriteLine($"Wyslano wiadomosc #{w.Id} o {w.GodzinaWyslania:HH:mm}.");
                break;

            case "2":
                foreach (var msg in service.PobierzWiadomosci())
                {
                    System.Console.WriteLine($"[{msg.GodzinaWyslania:HH:mm}] {msg.Nadawca} -> {msg.Odbiorca}: {msg.Tekst}");
                }
                break;
        }

        Pause();
    }

    private static void Pause()
    {
        System.Console.WriteLine("\nNacisnij dowolny klawisz, aby kontynuowac...");
        System.Console.ReadKey(true);
    }
}