using Project.DAL;
using Project.DTO;
using Project.Enums;
using Project.Model;
using Project.Services.Interfaces;

namespace Project.Services.Services;

public class UzytkownikService : IUzytkownikService
{
    private readonly DataStore _store;

    public UzytkownikService(DataStore store) => _store = store;

    public Uzytkownik DodajPracownika(CreateUzytkownikDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.ImieNazwisko))
            throw new ArgumentException("Imię i nazwisko jest wymagane.");

        var u = new Uzytkownik
        {
            Id = _store.GetNextUzytkownikId(),
            ImieNazwisko = dto.ImieNazwisko.Trim(),
            NumerTelefonu = dto.NumerTelefonu.Trim(),
            Rola = dto.Rola
        };

        _store.Uzytkownicy.Add(u);
        return u;
    }

    public Uzytkownik? PobierzPoId(int id) =>
        _store.Uzytkownicy.FirstOrDefault(u => u.Id == id);

    public IReadOnlyList<Uzytkownik> PobierzWszystkich() => _store.Uzytkownicy;
}