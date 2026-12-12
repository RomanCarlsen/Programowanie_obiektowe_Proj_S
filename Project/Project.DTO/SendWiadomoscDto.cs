namespace Project.DTO;

public class SendWiadomoscDto
{
    public string Nadawca { get; set; } = string.Empty;
    public string Odbiorca { get; set; } = string.Empty;
    public string Tekst { get; set; } = string.Empty;
}