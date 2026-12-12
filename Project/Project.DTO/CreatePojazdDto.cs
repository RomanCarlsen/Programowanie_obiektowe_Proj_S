using Project.Enums;

namespace Project.DTO;

public class CreatePojazdDto
{
    public TypPojazdu Typ { get; set; }
    public string NumerRejestracyjny { get; set; } = string.Empty;
    public int? PrzypisanyKurierId { get; set; }
}