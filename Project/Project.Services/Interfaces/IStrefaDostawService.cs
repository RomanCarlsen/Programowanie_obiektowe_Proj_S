using Project.Model;

namespace Project.Services.Interfaces;

public interface IStrefaDostawService
{
    StrefaDostaw DodajStrefe(string nazwa, string granice, decimal stawkaZaKm);
    void UstawCennik(decimal stawkaBazowa, decimal stawkaZaKg);
    decimal StawkaBazowa { get; }
    decimal StawkaZaKg { get; }
    StrefaDostaw? PobierzPoId(int id);
    IReadOnlyList<StrefaDostaw> PobierzWszystkie();
}