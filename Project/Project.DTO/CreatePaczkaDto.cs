namespace Project.DTO;

public class CreatePaczkaDto
{
    public double Waga { get; set; }
    public string Wymiary { get; set; } = string.Empty;
    public string AdresNadawcy { get; set; } = string.Empty;
    public string AdresOdbiorcy { get; set; } = string.Empty;
    public int? KlientId { get; set; }
    public int? StrefaDostawId { get; set; }
}