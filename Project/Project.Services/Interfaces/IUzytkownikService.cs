using Project.DTO;
using Project.Model;

namespace Project.Services.Interfaces;

public interface IUzytkownikService
{
    Uzytkownik DodajPracownika(CreateUzytkownikDto dto);
    Uzytkownik? PobierzPoId(int id);
    IReadOnlyList<Uzytkownik> PobierzWszystkich();
}