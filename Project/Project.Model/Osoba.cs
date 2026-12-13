namespace Project.Model;

public abstract class Osoba
{
    public int Id { get; set; }
    public string ImieNazwisko { get; set; } = string.Empty;
    public string NumerTelefonu { get; set; } = string.Empty;

    public abstract string PobierzOpis();
}