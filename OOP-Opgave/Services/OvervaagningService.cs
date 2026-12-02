using OOP_Opgave.Models;

namespace OOP_Opgave.Services;

public class OvervaagningService
{
    // Event: andre dele af programmet kan abonnere på advarsler.
    public event Action<string>? Advarsel;

    // Callback: metoden modtager en funktion, der afgør om et køretøj skal advare.
    public void KontrollerBatteri(IEnumerable<Koeretoj> koeretoejer, Func<Koeretoj, bool> skalAdvare)
    {
        foreach (Koeretoj koeretoj in koeretoejer)
        {
            if (skalAdvare(koeretoj))
            {
                string besked = $"ADVARSEL: {koeretoj.Registreringsnummer} har kun {koeretoj.BatteriProcent}% batteri.";
                Advarsel?.Invoke(besked);
            }
        }
    }
}
