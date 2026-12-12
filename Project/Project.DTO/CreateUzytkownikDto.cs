using Project.Enums;

namespace Project.DTO;

public class CreateUzytkownikDto
{
    public string ImieNazwisko { get; set; } = string.Empty;
    public string NumerTelefonu { get; set; } = string.Empty;
    public RolaUzytkownika Rola { get; set; }
}