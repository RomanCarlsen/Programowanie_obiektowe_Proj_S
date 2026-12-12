using Project.DTO;
using Project.Model;

namespace Project.Services.Interfaces;

public interface IPojazdService
{
    Pojazd DodajPojazd(CreatePojazdDto dto);
    void PrzypiszKuriera(int pojazdId, int kurierId);
    IReadOnlyList<Pojazd> PobierzWszystkie();
}