namespace BilPark.Core.Services;

public class BilparkService
{
    private readonly object laas = new();

    private int samletEnergiforbrug;

    public int SamletEnergiforbrug
    {
        get
        {
            lock (laas)
            {
                return samletEnergiforbrug;
            }
        }
    }

    public void RegistrerEnergiforbrug(int forbrug)
    {
        lock (laas)
        {
            samletEnergiforbrug += forbrug;
        }
    }
}