using Project.DAL;
using Project.DTO;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class WiadomoscService : IWiadomoscService
{
    private readonly DataStore _store;

    public WiadomoscService(DataStore store) => _store = store;

    public Wiadomosc WyslijWiadomosc(SendWiadomoscDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.Tekst))
            throw new ArgumentException("Treść wiadomości nie może być pusta.");

        var w = new Wiadomosc
        {
            Id = _store.GetNextWiadomoscId(),
            Nadawca = string.IsNullOrWhiteSpace(dto.Nadawca) ? "System" : dto.Nadawca.Trim(),
            Odbiorca = string.IsNullOrWhiteSpace(dto.Odbiorca) ? "Wszyscy" : dto.Odbiorca.Trim(),
            Tekst = dto.Tekst.Trim(),
            GodzinaWyslania = DateTime.Now
        };

        _store.Wiadomosci.Add(w);
        return w;
    }

    public IReadOnlyList<Wiadomosc> PobierzWszystkie() => _store.Wiadomosci;
}