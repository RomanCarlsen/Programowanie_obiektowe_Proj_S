using Project.DAL;
using Project.DTO;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class UzytkownikService : IUzytkownikService
{
    private readonly AppDbContext _db;

    public UzytkownikService(AppDbContext db) => _db = db;

    public Uzytkownik DodajPracownika(CreateUzytkownikDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.ImieNazwisko))
            throw new ArgumentException("Imię i nazwisko jest wymagane.");

        var u = new Uzytkownik
        {
            ImieNazwisko = dto.ImieNazwisko.Trim(),
            NumerTelefonu = dto.NumerTelefonu.Trim(),
            Rola = dto.Rola
        };

        _db.Uzytkownicy.Add(u);
        _db.SaveChanges();
        return u;
    }

    public Uzytkownik? PobierzPoId(int id) =>
        _db.Uzytkownicy.FirstOrDefault(u => u.Id == id);

    public IReadOnlyList<Uzytkownik> PobierzWszystkich() =>
        _db.Uzytkownicy.ToList();
}