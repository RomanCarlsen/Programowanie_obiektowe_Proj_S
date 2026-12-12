using System.Globalization;
using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Extensions;
using Project.Model;
using Project.Services.Interfaces;
using Project.Services.Services;

namespace Project.Console;
 
internal class Program
{
    static void Main(string[] args)
    {
        System.Console.OutputEncoding = System.Text.Encoding.UTF8;
        System.Console.InputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        var store = new DataStore();
        IStrefaDostawService strefaService = new StrefaDostawService(store);
        IUzytkownikService uzytkownikService = new UzytkownikService(store);
        IPojazdService pojazdService = new PojazdService(store);
        IPaczkaService paczkaService = new PaczkaService(store, strefaService);
        IWiadomoscService wiadomoscService = new WiadomoscService(store);

        int? currentStrefaId = strefaService.PobierzWszystkie().FirstOrDefault()?.Id;

        while (true)
        {
            System.Console.Clear();
            var aktywnaStrefa = currentStrefaId.HasValue
                ? strefaService.PobierzPoId(currentStrefaId.Value)
                : null;

            System.Console.WriteLine("=== SYSTEM WSPOMAGAJĄCY DZIAŁANIE FIRMY KURIERSKIEJ ===");
            System.Console.WriteLine($"Aktywna strefa dostaw: {aktywnaStrefa?.NazwaStrefy ?? "Nie wybrano"} | Cennik: baza {strefaService.StawkaBazowa.FormatCena()}, {strefaService.StawkaZaKg.FormatCena()}/kg\n");

            var section = Menu(
                "1. Strefy dostaw i cennik",
                "2. Pracownicy i pojazdy",
                "3. Obsługa paczek",
                "4. Trasa i raporty kuriera",
                "5. Wiadomości",
                "0. Wyjście");

            if (section == "0")
                return;

            if (!int.TryParse(section, out int number) || number < 1 || number > 5)
                continue;

            while (true)
            {
                System.Console.Clear();
                aktywnaStrefa = currentStrefaId.HasValue
                    ? strefaService.PobierzPoId(currentStrefaId.Value)
                    : null;

                System.Console.WriteLine($"Aktywna strefa dostaw: {aktywnaStrefa?.NazwaStrefy ?? "Nie wybrano"}\n");

                try
                {
                    string choice = "";

                    switch (section)
                    {
                        case "1":
                            System.Console.WriteLine("=== STREFY DOSTAW I CENNIK ===");
                            choice = Menu(
                                "1. Wyświetl strefy dostaw",
                                "2. Dodaj strefę dostaw",
                                "3. Wybierz aktywną strefę",
                                "4. Ustaw cennik",
                                "0. Powrót");

                            if (choice == "0") break;

                            switch (choice)
                            {
                                case "1":
                                    foreach (var s in strefaService.PobierzWszystkie())
                                        System.Console.WriteLine($"{s.Id}. {s.NazwaStrefy} ({s.Granice}) | Dopłata: {s.StawkaZaKm.FormatCena()}");
                                    break;

                                case "2":
                                    var nowa = strefaService.DodajStrefe(
                                        Read("Nazwa strefy"),
                                        Read("Granice"),
                                        Positive("Dopłata za strefę"));
                                    currentStrefaId = nowa.Id;
                                    System.Console.WriteLine($"Dodano strefę #{nowa.Id}: {nowa.NazwaStrefy} (ustawiono jako aktywną).");
                                    break;

                                case "3":
                                    var strefy = strefaService.PobierzWszystkie().ToList();
                                    var wybranaStrefa = WybierzZListy(
                                        "Wybierz strefę dostaw:",
                                        strefy,
                                        s => $"{s.NazwaStrefy} ({s.Granice})");
                                    if (wybranaStrefa != null)
                                    {
                                        currentStrefaId = wybranaStrefa.Id;
                                        System.Console.WriteLine($"Wybrano aktywną strefę: {wybranaStrefa.NazwaStrefy}.");
                                    }
                                    break;

                                case "4":
                                    strefaService.UstawCennik(
                                        Positive("Nowa stawka bazowa"),
                                        Positive("Nowa stawka za kg"));
                                    System.Console.WriteLine("Zaktualizowano cennik.");
                                    break;
                            }
                            break;

                        case "2":
                            System.Console.WriteLine("=== PRACOWNICY I POJAZDY ===");
                            choice = Menu(
                                "1. Dodaj pracownika / kuriera",
                                "2. Wyświetl użytkowników",
                                "3. Dodaj pojazd",
                                "4. Wyświetl pojazdy",
                                "5. Przypisz kuriera do pojazdu",
                                "0. Powrót");

                            if (choice == "0") break;

                            switch (choice)
                            {
                                case "1":
                                    System.Console.WriteLine("Rola: 2 - Kurier, 3 - Pracownik");
                                    int r = Int("Wybierz rolę");
                                    var rola = Enum.IsDefined(typeof(RolaUzytkownika), r)
                                        ? (RolaUzytkownika)r
                                        : RolaUzytkownika.Pracownik;

                                    var u = uzytkownikService.DodajPracownika(new CreateUzytkownikDto
                                    {
                                        ImieNazwisko = Read("Imię i nazwisko"),
                                        NumerTelefonu = Read("Numer telefonu"),
                                        Rola = rola
                                    });
                                    System.Console.WriteLine($"Dodano #{u.Id}: {u.ImieNazwisko} ({u.Rola}).");
                                    break;

                                case "2":
                                    foreach (var item in uzytkownikService.PobierzWszystkich())
                                        System.Console.WriteLine($"#{item.Id} | {item.ImieNazwisko} | {item.NumerTelefonu} | {item.Rola}");
                                    break;

                                case "3":
                                    System.Console.WriteLine("Typ: 1 - Osobowy, 2 - Dostawczy, 3 - Motocykl, 4 - Rower");
                                    int t = Int("Wybierz typ");
                                    var typ = Enum.IsDefined(typeof(TypPojazdu), t)
                                        ? (TypPojazdu)t
                                        : TypPojazdu.Dostawczy;

                                    var nr = Read("Numer rejestracyjny");

                                    var kurierzy = uzytkownikService.PobierzWszystkich()
                                        .Where(x => x.Rola == RolaUzytkownika.Kurier)
                                        .ToList();

                                    int? kurierId = null;
                                    if (kurierzy.Count > 0 && TakNie("Czy od razu przypisać kuriera do tego pojazdu?"))
                                    {
                                        var wybranyKurier = WybierzZListy(
                                            "Dostępni kurierzy:",
                                            kurierzy,
                                            k => $"{k.ImieNazwisko} ({k.NumerTelefonu})");
                                        kurierId = wybranyKurier?.Id;
                                    }

                                    var p = pojazdService.DodajPojazd(new CreatePojazdDto
                                    {
                                        Typ = typ,
                                        NumerRejestracyjny = nr,
                                        PrzypisanyKurierId = kurierId
                                    });
                                    System.Console.WriteLine($"Dodano pojazd #{p.IdPojazdu}: {p.NumerRejestracyjny} | Kurier: {p.PrzypisanyKurier?.ImieNazwisko ?? "Brak"}.");
                                    break;

                                case "4":
                                    foreach (var v in pojazdService.PobierzWszystkie())
                                        System.Console.WriteLine($"#{v.IdPojazdu} | {v.NumerRejestracyjny} | {v.Typ} | Kurier: {v.PrzypisanyKurier?.ImieNazwisko ?? "Brak"}");
                                    break;

                                case "5":
                                    var pojazdy = pojazdService.PobierzWszystkie().ToList();
                                    var dostepniKurierzy = uzytkownikService.PobierzWszystkich()
                                        .Where(x => x.Rola == RolaUzytkownika.Kurier)
                                        .ToList();

                                    var wybranyPojazd = WybierzZListy(
                                        "Wybierz pojazd:",
                                        pojazdy,
                                        v => $"{v.NumerRejestracyjny} ({v.Typ}) [Obecny: {v.PrzypisanyKurier?.ImieNazwisko ?? "Brak"}]");
                                    if (wybranyPojazd == null) break;

                                    var kurierDoPrzypisania = WybierzZListy(
                                        "Wybierz kuriera:",
                                        dostepniKurierzy,
                                        k => $"{k.ImieNazwisko} ({k.NumerTelefonu})");
                                    if (kurierDoPrzypisania == null) break;

                                    pojazdService.PrzypiszKuriera(wybranyPojazd.IdPojazdu, kurierDoPrzypisania.Id);
                                    System.Console.WriteLine($"Przypisano kuriera {kurierDoPrzypisania.ImieNazwisko} do pojazdu {wybranyPojazd.NumerRejestracyjny}.");
                                    break;
                            }
                            break;

                        case "3":
                            System.Console.WriteLine("=== OBSŁUGA PACZEK ===");
                            choice = Menu(
                                "1. Stwórz zamówienie (paczka)",
                                "2. Wyświetl wszystkie paczki",
                                "3. Sprawdź status paczki",
                                "4. Przypisz pojazd do paczki",
                                "5. Anuluj paczkę",
                                "0. Powrót");

                            if (choice == "0") break;

                            switch (choice)
                            {
                                case "1":
                                    var paczka = paczkaService.StworzZamowienie(new CreatePaczkaDto
                                    {
                                        Waga = (double)Positive("Waga (kg)"),
                                        Wymiary = Read("Wymiary (np. 30x20x15)"),
                                        AdresNadawcy = Read("Adres nadawcy"),
                                        AdresOdbiorcy = Read("Adres odbiorcy"),
                                        KlientId = uzytkownikService.PobierzWszystkich().FirstOrDefault(u => u.Rola == RolaUzytkownika.Klient)?.Id,
                                        StrefaDostawId = currentStrefaId
                                    });
                                    System.Console.WriteLine($"Utworzono paczkę #{paczka.IdPaczki} | Cena: {paczka.Cena.FormatCena()} | Status: {paczka.Status.ToPolishLabel()}");
                                    break;

                                case "2":
                                    foreach (var item in paczkaService.PobierzWszystkie())
                                        System.Console.WriteLine($"#{item.IdPaczki} | {item.AdresNadawcy} -> {item.AdresOdbiorcy} | {item.Cena.FormatCena()} | Opł.: {item.Oplacone.FormatOplacone()} | {item.Status.ToPolishLabel()}");
                                    break;

                                case "3":
                                    var paczkiDoSprawdzenia = paczkaService.PobierzWszystkie().ToList();
                                    var wybranaDoStatusu = WybierzZListy(
                                        "Wybierz paczkę:",
                                        paczkiDoSprawdzenia,
                                        p => $"#{p.IdPaczki}: {p.AdresNadawcy} -> {p.AdresOdbiorcy}");
                                    if (wybranaDoStatusu != null)
                                    {
                                        var status = paczkaService.SprawdzStatus(wybranaDoStatusu.IdPaczki);
                                        System.Console.WriteLine($"Status paczki #{wybranaDoStatusu.IdPaczki}: {status?.ToPolishLabel() ?? "Nieznany"}");
                                    }
                                    break;

                                case "4":
                                    var aktywnePaczki = paczkaService.PobierzWszystkie()
                                        .Where(p => p.Status != StatusPaczki.Dostarczona && p.Status != StatusPaczki.Anulowana)
                                        .ToList();
                                    var paczkaDoAuta = WybierzZListy(
                                        "Wybierz paczkę:",
                                        aktywnePaczki,
                                        p => $"#{p.IdPaczki}: {p.AdresOdbiorcy} [{p.Status.ToPolishLabel()}]");
                                    if (paczkaDoAuta == null) break;

                                    var dostepnePojazdy = pojazdService.PobierzWszystkie().ToList();
                                    var autoDoPaczki = WybierzZListy(
                                        "Wybierz pojazd:",
                                        dostepnePojazdy,
                                        v => $"{v.NumerRejestracyjny} ({v.Typ}) [Kurier: {v.PrzypisanyKurier?.ImieNazwisko ?? "Brak"}]");
                                    if (autoDoPaczki == null) break;

                                    paczkaService.PrzypiszPojazd(paczkaDoAuta.IdPaczki, autoDoPaczki.IdPojazdu);
                                    System.Console.WriteLine($"Przypisano pojazd {autoDoPaczki.NumerRejestracyjny} do paczki #{paczkaDoAuta.IdPaczki} (status: W drodze).");
                                    break;

                                case "5":
                                    var paczkiDoAnulowania = paczkaService.PobierzWszystkie()
                                        .Where(p => p.Status != StatusPaczki.Dostarczona && p.Status != StatusPaczki.Anulowana)
                                        .ToList();
                                    var paczkaAnulowana = WybierzZListy(
                                        "Wybierz paczkę do anulowania:",
                                        paczkiDoAnulowania,
                                        p => $"#{p.IdPaczki}: {p.AdresNadawcy} -> {p.AdresOdbiorcy} [{p.Status.ToPolishLabel()}]");
                                    if (paczkaAnulowana != null)
                                    {
                                        paczkaService.ZmienStatus(paczkaAnulowana.IdPaczki, StatusPaczki.Anulowana);
                                        System.Console.WriteLine($"Anulowano paczkę #{paczkaAnulowana.IdPaczki}.");
                                    }
                                    break;
                            }
                            break;

                        case "4":
                            System.Console.WriteLine("=== TRASA I RAPORTY KURIERA ===");
                            choice = Menu(
                                "1. Optymalizuj trasę",
                                "2. Potwierdź odbiór paczki",
                                "3. Generuj raport",
                                "0. Powrót");

                            if (choice == "0") break;

                            switch (choice)
                            {
                                case "1":
                                    var trasa = paczkaService.OptymalizujTrase(currentStrefaId);
                                    int lp = 1;
                                    foreach (var item in trasa)
                                        System.Console.WriteLine($"{lp++}. Paczka #{item.IdPaczki} -> {item.AdresOdbiorcy} ({item.Waga} kg, Opł.: {item.Oplacone.FormatOplacone()})");
                                    if (trasa.Count == 0)
                                        System.Console.WriteLine("Brak aktywnych paczek w tej strefie.");
                                    break;

                                case "2":
                                    var paczkiDoOdbioru = paczkaService.PobierzWszystkie()
                                        .Where(p => p.Status != StatusPaczki.Dostarczona && p.Status != StatusPaczki.Anulowana)
                                        .ToList();
                                    var odebranaPaczka = WybierzZListy(
                                        "Wybierz paczkę do potwierdzenia odbioru:",
                                        paczkiDoOdbioru,
                                        p => $"#{p.IdPaczki}: {p.AdresOdbiorcy} | {p.Cena.FormatCena()} | Opł.: {p.Oplacone.FormatOplacone()}");
                                    if (odebranaPaczka != null)
                                    {
                                        paczkaService.PotwierdzOdbior(odebranaPaczka.IdPaczki, oplacone: true);
                                        System.Console.WriteLine($"Potwierdzono odbiór paczki #{odebranaPaczka.IdPaczki}.");
                                    }
                                    break;

                                case "3":
                                    System.Console.WriteLine(paczkaService.GenerujRaport());
                                    break;
                            }
                            break;

                        case "5":
                            System.Console.WriteLine("=== WIADOMOŚCI ===");
                            choice = Menu(
                                "1. Wyślij wiadomość",
                                "2. Wyświetl wiadomości",
                                "0. Powrót");

                            if (choice == "0") break;

                            switch (choice)
                            {
                                case "1":
                                    var w = wiadomoscService.WyslijWiadomosc(new SendWiadomoscDto
                                    {
                                        Nadawca = Read("Nadawca"),
                                        Odbiorca = Read("Odbiorca"),
                                        Tekst = Read("Treść")
                                    });
                                    System.Console.WriteLine($"Wysłano wiadomość #{w.Id}.");
                                    break;

                                case "2":
                                    foreach (var m in wiadomoscService.PobierzWszystkie())
                                        System.Console.WriteLine($"[{m.GodzinaWyslania:HH:mm}] {m.Nadawca} -> {m.Odbiorca}: {m.Tekst}");
                                    break;
                            }
                            break;
                    }

                    if (choice == "0") break;
                }
                catch (Exception e)
                {
                    System.Console.WriteLine($"Błąd: {ErrorMessage(e)}");
                }

                Pause();
            }
        }
    }

    static T? WybierzZListy<T>(string tytul, List<T> elementy, Func<T, string> opis) where T : class
    {
        if (elementy.Count == 0)
        {
            System.Console.WriteLine($"{tytul} Brak dostępnych pozycji.");
            return null;
        }

        System.Console.WriteLine(tytul);
        for (int i = 0; i < elementy.Count; i++)
            System.Console.WriteLine($"  {i + 1}. {opis(elementy[i])}");
        System.Console.WriteLine("  0. Anuluj wybór");

        int numer = Int("Wybierz numer z listy");
        if (numer < 1 || numer > elementy.Count)
            return null;

        return elementy[numer - 1];
    }

    static bool TakNie(string pytanie)
    {
        System.Console.Write($"{pytanie} (t/n): ");
        var odp = (System.Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        return odp is "t" or "tak" or "y" or "yes" or "1";
    }

    static string Menu(params string[] options)
    {
        foreach (var option in options) System.Console.WriteLine(option);
        return Read("Wybierz opcję");
    }

    static string Read(string label)
    {
        System.Console.Write($"{label}: ");
        return System.Console.ReadLine() ?? "";
    }

    static int Int(string label)
    {
        if (!int.TryParse(Read(label), out int value) || value < 0)
            throw new FormatException($"{label}: wprowadź poprawną liczbę całkowitą.");
        return value;
    }

    static decimal Positive(string label)
    {
        if (!decimal.TryParse(Read(label), out decimal value))
            throw new FormatException($"{label}: wprowadź poprawną liczbę.");
        if (value <= 0)
            throw new ArgumentException($"{label}: wartość musi być większa od zera.");
        return value;
    }

    static void Pause()
    {
        System.Console.WriteLine("\nNaciśnij dowolny klawisz...");
        System.Console.ReadKey(true);
    }

    static string ErrorMessage(Exception e)
    {
        if (e is ArgumentNullException) return "Nie podano wymaganych danych.";
        if (e is ArgumentOutOfRangeException) return "Wartość jest poza dozwolonym zakresem.";
        if (e is FormatException or ArgumentException or InvalidOperationException) return e.Message;
        return $"Wystąpił nieoczekiwany błąd ({e.GetType().Name}).";
    }
}