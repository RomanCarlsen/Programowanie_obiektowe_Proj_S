using Project.Enums;

namespace Project.Model;

public class Paczka
{
    public int IdPaczki { get; set; }
    public double Waga { get; set; }
    public string Wymiary { get; set; } = string.Empty;
    public string AdresNadawcy { get; set; } = string.Empty;
    public string AdresOdbiorcy { get; set; } = string.Empty;
    public DateTime DataGodzina { get; set; } = DateTime.Now;
    public StatusPaczki Status { get; set; } = StatusPaczki.Utworzona;
    public decimal Cena { get; set; }
    public bool Oplacone { get; set; }

    public int? KlientId { get; set; }
    public Uzytkownik? Klient { get; set; }

    public int? StrefaDostawId { get; set; }
    public StrefaDostaw? StrefaDostaw { get; set; }

    public int? PojazdId { get; set; }
    public Pojazd? Pojazd { get; set; }
}