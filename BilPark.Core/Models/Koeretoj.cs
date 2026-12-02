using System.ComponentModel;

namespace BilPark.Core.Models;

public abstract class Koeretoj : INotifyPropertyChanged
{
    private readonly object laas = new();

    private string registreringsnummer = "";
    private int batteriProcent;
    private double kilometerstand;

    public event PropertyChangedEventHandler? PropertyChanged;

    protected Koeretoj(
        string registreringsnummer,
        int batteriProcent,
        double kilometerstand)
    {
        Registreringsnummer = registreringsnummer;
        BatteriProcent = batteriProcent;
        Kilometerstand = kilometerstand;
    }

    public string Registreringsnummer
    {
        get
        {
            lock (laas)
                return registreringsnummer;
        }

        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    "Registreringsnummer må ikke være tomt.");

            lock (laas)
                registreringsnummer = value;

            OnPropertyChanged(nameof(Registreringsnummer));
        }
    }

    public int BatteriProcent
    {
        get
        {
            lock (laas)
                return batteriProcent;
        }

        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(BatteriProcent),
                    "Batteriprocent skal være mellem 0 og 100.");

            lock (laas)
                batteriProcent = value;

            OnPropertyChanged(nameof(BatteriProcent));
            OnPropertyChanged(nameof(Raekkevidde));
        }
    }

    public double Kilometerstand
    {
        get
        {
            lock (laas)
                return kilometerstand;
        }

        set
        {
            if (value < 0 || !double.IsFinite(value))
                throw new ArgumentOutOfRangeException(
                    nameof(Kilometerstand),
                    "Ugyldig kilometerstand.");

            lock (laas)
                kilometerstand = value;

            OnPropertyChanged(nameof(Kilometerstand));
        }
    }

    public double Raekkevidde =>
        Math.Round(BeregnRækkevidde(), 2);

    public bool ReducerBatteri()
    {
        lock (laas)
        {
            if (batteriProcent <= 0)
                return false;

            batteriProcent--;
        }

        return true;
    }

    public void OpdaterBatteriVisning()
    {
        OnPropertyChanged(nameof(BatteriProcent));
        OnPropertyChanged(nameof(Raekkevidde));
    }

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    public abstract double BeregnRækkevidde();

    protected abstract double BatteriKapacitet { get; }

    public double BeregnLadetid(double ladeEffektKW)
    {
        return BeregnLadetid(ladeEffektKW, 20);
    }

    public double BeregnLadetid(
        double ladeEffektKW,
        double temperatur)
    {
        if (ladeEffektKW <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(ladeEffektKW));

        double energi =
            BatteriKapacitet * (100 - BatteriProcent) / 100.0;

        double timer = energi / ladeEffektKW;

        if (temperatur < 10)
            timer *= 1.2;

        return timer;
    }
}