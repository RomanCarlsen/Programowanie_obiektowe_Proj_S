using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Extensions;
using Project.Services.Interfaces;
using Project.Services.Services;

namespace Project.Console;

internal class Program
{
    static void Main(string[] args)
    {
        System.Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = new CultureInfo("pl-PL");

        // Створюємо контекст бази даних SQLite через фабрику та dbPath
        var factory = new AppDbContextFactory();
        var dbPath = Path.Combine(AppContext.BaseDirectory, "kurier.db");
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

        using var db = options != null ? new AppDbContext(options) : factory.CreateDbContext(args);
        db.Database.Migrate();

        IStrefaDostawService strefaService = new StrefaDostawService(db);
        IUzytkownikService uzytkownikService = new UzytkownikService(db);
        IPojazdService pojazdService = new PojazdService(db);
        IPaczkaService paczkaService = new PaczkaService(db, strefaService);
        IWiadomoscService wiadomoscService = new WiadomoscService(db);

        while (true)
        {
            System.Console.Clear();
            System.Console.WriteLine("=== SYSTEM FIRMY KURIERSKIEJ ===");
            System.Console.WriteLine("1. Stwórz zamówienie (paczka)");
            System.Console.WriteLine("2. Pokaż wszystkie paczki");
            System.Console.WriteLine("3. Sprawdź status paczki");
            System.Console.WriteLine("4. Potwierdź odbiór paczki");
            System.Console.WriteLine("5. Optymalizuj trasę");
            System.Console.WriteLine("6. Dodaj pracownika / pojazd / pokaż osoby");
            System.Console.WriteLine("7. Ustaw cennik");
            System.Console.WriteLine("8. Generuj raport");
            System.Console.WriteLine("9. Wiadomości");
            System.Console.WriteLine("0. Wyjście");
            System.Console.Write("Wybierz opcję: ");

            string choice = System.Console.ReadLine() ?? "";
            System.Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        System.Console.Write("Waga (kg): ");
                        double waga = double.Parse(System.Console.ReadLine() ?? "1");

                        System.Console.Write("Wymiary: ");
                        string wymiary = System.Console.ReadLine() ?? "30x20x15";

                        System.Console.Write("Adres nadawcy: ");
                        string nadawca = System.Console.ReadLine() ?? "";

                        System.Console.Write("Adres odbiorcy: ");
                        string odbiorca = System.Console.ReadLine() ?? "";

                        var paczka = paczkaService.StworzZamowienie(new CreatePaczkaDto
                        {
                            Waga = waga,
                            Wymiary = wymiary,
                            AdresNadawcy = nadawca,
                            AdresOdbiorcy = odbiorca
                        });

                        System.Console.WriteLine($"Dodano paczkę #{paczka.IdPaczki}, cena: {paczka.Cena.FormatCena()}");
                        break;

                    case "2":
                        foreach (var p in paczkaService.PobierzWszystkie())
                        {
                            System.Console.WriteLine($"#{p.IdPaczki} | {p.AdresNadawcy} -> {p.AdresOdbiorcy} | {p.Cena.FormatCena()} | {p.Status.ToPolishLabel()}");
                        }
                        break;

                    case "3":
                        System.Console.Write("Podaj ID paczki: ");
                        int idStatus = int.Parse(System.Console.ReadLine() ?? "0");
                        var status = paczkaService.SprawdzStatus(idStatus);
                        System.Console.WriteLine(status.HasValue
                            ? $"Status: {status.Value.ToPolishLabel()}"
                            : "Nie znaleziono paczki.");
                        break;

                    case "4":
                        System.Console.Write("Podaj ID paczki: ");
                        int idOdbior = int.Parse(System.Console.ReadLine() ?? "0");
                        paczkaService.PotwierdzOdbior(idOdbior);
                        System.Console.WriteLine("Potwierdzono odbiór.");
                        break;

                    case "5":
                        var trasa = paczkaService.OptymalizujTrase();
                        foreach (var p in trasa)
                        {
                            System.Console.WriteLine($"Paczka #{p.IdPaczki} -> {p.AdresOdbiorcy} ({p.Waga} kg)");
                        }
                        break;

                    case "6":
                        System.Console.WriteLine("1 - Dodaj pracownika/kuriera, 2 - Dodaj pojazd, 3 - Pokaż pracowników i kurierów");
                        string sub = System.Console.ReadLine() ?? "";
                        if (sub == "1")
                        {
                            System.Console.Write("Imię i nazwisko: ");
                            string imie = System.Console.ReadLine() ?? "";
                            System.Console.Write("Telefon: ");
                            string tel = System.Console.ReadLine() ?? "";
                            System.Console.WriteLine("Rola: 2 - Kurier, 3 - Pracownik");
                            int rolaNum = int.Parse(System.Console.ReadLine() ?? "2");
                            var rola = rolaNum == 3 ? RolaUzytkownika.Pracownik : RolaUzytkownika.Kurier;

                            var u = uzytkownikService.DodajPracownika(new CreateUzytkownikDto
                            {
                                ImieNazwisko = imie,
                                NumerTelefonu = tel,
                                Rola = rola
                            });
                            System.Console.WriteLine($"Dodano #{u.Id}: {u.PobierzOpis()}");
                        }
                        else if (sub == "2")
                        {
                            System.Console.Write("Numer rejestracyjny: ");
                            string nr = System.Console.ReadLine() ?? "";

                            var v = pojazdService.DodajPojazd(new CreatePojazdDto
                            {
                                Typ = TypPojazdu.Dostawczy,
                                NumerRejestracyjny = nr
                            });
                            System.Console.WriteLine($"Dodano pojazd #{v.IdPojazdu}: {v.NumerRejestracyjny}");
                        }
                        else if (sub == "3")
                        {
                            var osoby = uzytkownikService.PobierzWszystkich()
                                .Where(u => u.Rola == RolaUzytkownika.Kurier || u.Rola == RolaUzytkownika.Pracownik)
                                .ToList();

                            if (osoby.Count == 0)
                            {
                                System.Console.WriteLine("Brak pracowników i kurierów.");
                            }
                            else
                            {
                                foreach (var u in osoby)
                                {
                                    System.Console.WriteLine($"#{u.Id} {u.PobierzOpis()}");
                                }
                            }
                        }
                        break;

                    case "7":
                        System.Console.Write("Stawka bazowa: ");
                        decimal baza = decimal.Parse(System.Console.ReadLine() ?? "10");
                        System.Console.Write("Stawka za kg: ");
                        decimal zaKg = decimal.Parse(System.Console.ReadLine() ?? "2.5");
                        strefaService.UstawCennik(baza, zaKg);
                        System.Console.WriteLine("Cennik zapisany.");
                        break;

                    case "8":
                        System.Console.WriteLine(paczkaService.GenerujRaport());
                        break;

                    case "9":
                        System.Console.WriteLine("1 - Wyślij wiadomość, 2 - Pokaż wiadomości");
                        string msgChoice = System.Console.ReadLine() ?? "";
                        if (msgChoice == "1")
                        {
                            System.Console.Write("Nadawca: ");
                            string nad = System.Console.ReadLine() ?? "";
                            System.Console.Write("Odbiorca: ");
                            string odb = System.Console.ReadLine() ?? "";
                            System.Console.Write("Treść: ");
                            string tresc = System.Console.ReadLine() ?? "";

                            wiadomoscService.WyslijWiadomosc(new SendWiadomoscDto
                            {
                                Nadawca = nad,
                                Odbiorca = odb,
                                Tekst = tresc
                            });
                            System.Console.WriteLine("Wysłano wiadomość.");
                        }
                        else if (msgChoice == "2")
                        {
                            foreach (var m in wiadomoscService.PobierzWszystkie())
                            {
                                System.Console.WriteLine($"{m.Nadawca} -> {m.Odbiorca}: {m.Tekst}");
                            }
                        }
                        break;

                    case "0":
                        return;
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Błąd: {ex.Message}");
            }

            System.Console.WriteLine("\nNaciśnij dowolny klawisz...");
            System.Console.ReadKey(true);
        }
    }
}