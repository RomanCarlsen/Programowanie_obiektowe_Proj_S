using Project.DTO;
using Project.Model;

namespace Project.Services.Interfaces;

public interface IWiadomoscService
{
    Wiadomosc WyslijWiadomosc(SendWiadomoscDto dto);
    IReadOnlyList<Wiadomosc> PobierzWszystkie();
}