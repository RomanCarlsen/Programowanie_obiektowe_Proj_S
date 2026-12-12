using Project.Enums;

namespace Project.Extensions;

public static class PaczkaExtensions
{
    public static string ToPolishLabel(this StatusPaczki status) => status switch
    {
        StatusPaczki.Utworzona => "Utworzona",
        StatusPaczki.Nadana => "Nadana",
        StatusPaczki.WDrodze => "W drodze",
        StatusPaczki.Dostarczona => "Dostarczona",
        StatusPaczki.Anulowana => "Anulowana",
        _ => status.ToString()
    };

    public static string FormatCena(this decimal cena) => $"{cena:0.00} PLN";

    public static string FormatOplacone(this bool oplacone) => oplacone ? "TAK" : "NIE";
}