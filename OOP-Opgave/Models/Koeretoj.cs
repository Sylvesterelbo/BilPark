namespace OOP_Opgave.Models;

public abstract class Koeretoj
{
    private string registreringsnummer;
    private int batteriProcent;
    private double kilometerstand;

    protected Koeretoj(string registreringsnummer, int batteriProcent, double kilometerstand)
    {
        if (string.IsNullOrWhiteSpace(registreringsnummer))
            throw new ArgumentException("Registreringsnummer må ikke være tomt.", nameof(registreringsnummer));
        if (kilometerstand < 0)
            throw new ArgumentOutOfRangeException(nameof(kilometerstand), "Kilometerstand må ikke være negativ.");

        this.registreringsnummer = registreringsnummer;
        BatteriProcent = batteriProcent;
        this.kilometerstand = kilometerstand;
    }

    public string Registreringsnummer
    {
        get => registreringsnummer;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Registreringsnummer må ikke være tomt.", nameof(value));
            registreringsnummer = value;
        }
    }

    public int BatteriProcent
    {
        get => batteriProcent;
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(nameof(value), "Batteriprocent skal være mellem 0 og 100.");
            batteriProcent = value;
        }
    }

    public double Kilometerstand
    {
        get => kilometerstand;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Kilometerstand må ikke være negativ.");
            kilometerstand = value;
        }
    }

    public abstract double BeregnRækkevidde();

    // Overloading: samme metodenavn, men forskellige parametre.
    public double BeregnLadetid(double ladeEffektKW)
    {
        return BeregnLadetid( ladeEffektKW, 20);
    }

    public double BeregnLadetid(double ladeEffektKW, double temperatur)
    {
        if (ladeEffektKW <= 0)
            throw new ArgumentOutOfRangeException(nameof(ladeEffektKW), "Ladeeffekten skal være større end 0.");

        double kapacitet = BatteriKapacitet;
        double manglendeEnergi = kapacitet * (100 - BatteriProcent) / 100.0;
        double timer = manglendeEnergi / ladeEffektKW;

        // Enkel model: kulde gør opladningen langsommere.
        if (temperatur < 10)
            timer *= 1.2;

        return timer;
    }

    // Afledte klasser leverer batterikapaciteten.
    protected abstract double BatteriKapacitet { get; }

    public override string ToString()
    {
        return $"{GetType().Name}: {Registreringsnummer}, batteri {BatteriProcent}%, km {Kilometerstand:F0}";
    }
}
