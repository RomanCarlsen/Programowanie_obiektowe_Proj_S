namespace Project.Model;

public class StrefaDostaw
{
    public int Id { get; set; }
    public string NazwaStrefy { get; set; } = string.Empty;
    public string Granice { get; set; } = string.Empty;
    public decimal StawkaZaKm { get; set; }
}