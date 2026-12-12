using Project.DAL;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class StrefaDostawService : IStrefaDostawService
{
    private readonly DataStore _store;

    public StrefaDostawService(DataStore store) => _store = store;

    public decimal StawkaBazowa { get; private set; } = 10.00m;
    public decimal StawkaZaKg { get; private set; } = 2.50m;

    public StrefaDostaw DodajStrefe(string nazwa, string granice, decimal stawkaZaKm)
    {
        if (string.IsNullOrWhiteSpace(nazwa))
            throw new ArgumentException("Nazwa strefy jest wymagana.");
        if (stawkaZaKm < 0)
            throw new ArgumentOutOfRangeException(nameof(stawkaZaKm), "Stawka nie może być ujemna.");

        var strefa = new StrefaDostaw
        {
            Id = _store.GetNextStrefaId(),
            NazwaStrefy = nazwa.Trim(),
            Granice = granice.Trim(),
            StawkaZaKm = stawkaZaKm
        };

        _store.StrefyDostaw.Add(strefa);
        return strefa;
    }

    public void UstawCennik(decimal stawkaBazowa, decimal stawkaZaKg)
    {
        if (stawkaBazowa < 0 || stawkaZaKg < 0)
            throw new ArgumentOutOfRangeException("Stawki cennika nie mogą być ujemne.");

        StawkaBazowa = stawkaBazowa;
        StawkaZaKg = stawkaZaKg;
    }

    public StrefaDostaw? PobierzPoId(int id) =>
        _store.StrefyDostaw.FirstOrDefault(s => s.Id == id);

    public IReadOnlyList<StrefaDostaw> PobierzWszystkie() => _store.StrefyDostaw;
}