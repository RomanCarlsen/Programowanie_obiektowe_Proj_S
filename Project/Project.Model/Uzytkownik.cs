using Project.Enums;

namespace Project.Model;

public class Uzytkownik
{
    public int Id { get; set; }
    public string ImieNazwisko { get; set; } = string.Empty;
    public string NumerTelefonu { get; set; } = string.Empty;
    public RolaUzytkownika Rola { get; set; }
}