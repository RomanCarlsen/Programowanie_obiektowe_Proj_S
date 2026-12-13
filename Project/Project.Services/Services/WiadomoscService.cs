using Project.DAL;
using Project.DTO;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class WiadomoscService : IWiadomoscService
{
    private readonly AppDbContext _db;

    public WiadomoscService(AppDbContext db) => _db = db;

    public Wiadomosc WyslijWiadomosc(SendWiadomoscDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.Tekst))
            throw new ArgumentException("Treść wiadomości nie może być pusta.");

        var w = new Wiadomosc
        {
            Nadawca = string.IsNullOrWhiteSpace(dto.Nadawca) ? "System" : dto.Nadawca.Trim(),
            Odbiorca = string.IsNullOrWhiteSpace(dto.Odbiorca) ? "Wszyscy" : dto.Odbiorca.Trim(),
            Tekst = dto.Tekst.Trim(),
            GodzinaWyslania = DateTime.Now
        };

        _db.Wiadomosci.Add(w);
        _db.SaveChanges();
        return w;
    }

    public IReadOnlyList<Wiadomosc> PobierzWszystkie() =>
        _db.Wiadomosci.ToList();
}