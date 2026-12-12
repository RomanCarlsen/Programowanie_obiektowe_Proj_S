using Project.Enums;

namespace Project.Model;

public class Pojazd
{
    public int IdPojazdu { get; set; }
    public TypPojazdu Typ { get; set; }
    public string NumerRejestracyjny { get; set; } = string.Empty;
    public int? PrzypisanyKurierId { get; set; }
    public Uzytkownik? PrzypisanyKurier { get; set; }
}