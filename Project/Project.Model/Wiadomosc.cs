namespace Project.Model;

public class Wiadomosc
{
    public int Id { get; set; }
    public string Nadawca { get; set; } = string.Empty;
    public string Odbiorca { get; set; } = string.Empty;
    public string Tekst { get; set; } = string.Empty;
    public DateTime GodzinaWyslania { get; set; } = DateTime.Now;
}