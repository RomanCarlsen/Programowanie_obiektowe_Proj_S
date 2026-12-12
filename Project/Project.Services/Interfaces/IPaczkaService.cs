using Project.DTO;
using Project.Enums;
using Project.Model;

namespace Project.Services.Interfaces;

public interface IPaczkaService
{
    Paczka StworzZamowienie(CreatePaczkaDto dto);
    StatusPaczki? SprawdzStatus(int idPaczki);
    void PrzypiszPojazd(int idPaczki, int pojazdId);
    void ZmienStatus(int idPaczki, StatusPaczki nowyStatus);
    bool PotwierdzOdbior(int idPaczki, bool oplacone = true);
    List<Paczka> OptymalizujTrase(int? strefaId = null);
    string GenerujRaport();
    IReadOnlyList<Paczka> PobierzWszystkie();
}