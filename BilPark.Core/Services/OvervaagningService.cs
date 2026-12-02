using BilPark.Core.Models;

namespace BilPark.Core.Services;

public class OvervaagningService
{
    public event Action<string>? Advarsel;

    public void KontrollerBatteri(
        IEnumerable<Koeretoj> koeretoejer,
        Func<Koeretoj, bool> skalAdvare)
    {
        foreach (Koeretoj koeretoj in koeretoejer)
        {
            if (skalAdvare(koeretoj))
            {
                string besked =
                    $"{koeretoj.Registreringsnummer} " +
                    $"har kun {koeretoj.BatteriProcent}% batteri.";

                Advarsel?.Invoke(besked);
            }
        }
    }
}