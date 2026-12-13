using Project.Enums;

namespace Project.Model;

public class Uzytkownik : Osoba
{
    public RolaUzytkownika Rola { get; set; }

    public override string PobierzOpis()
    {
        return $"[{Rola}] {ImieNazwisko} (tel. {NumerTelefonu})";
    }
}