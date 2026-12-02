namespace OOP_Opgave.Services;

public class BilparkService
{
    private readonly object laas = new();
    private int samletEnergiforbrug;

    public int SamletEnergiforbrug
    {
        get
        {
            lock (laas)
                return samletEnergiforbrug;
        }
    }

    // Flere tasks kan kalde metoden samtidigt. lock beskytter den fælles tæller.
    public void RegistrerEnergiforbrug(int forbrug)
    {
        lock (laas)
        {
            samletEnergiforbrug += forbrug;
        }
    }
}
