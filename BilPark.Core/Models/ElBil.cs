namespace BilPark.Core.Models;

public class ElBil : Koeretoj
{
    public double BatteriKapacitetKWh { get; }

    public double ForbrugKWhPr100Km { get; }

    protected override double BatteriKapacitet
        => BatteriKapacitetKWh;

    public ElBil(
        string registreringsnummer,
        int batteriProcent,
        double kilometerstand,
        double batteriKapacitetKWh,
        double forbrugKWhPr100Km)
        : base(registreringsnummer,
               batteriProcent,
               kilometerstand)
    {
        if (batteriKapacitetKWh <= 0 ||
            !double.IsFinite(batteriKapacitetKWh))
            throw new ArgumentOutOfRangeException(
                nameof(batteriKapacitetKWh));

        if (forbrugKWhPr100Km <= 0 ||
            !double.IsFinite(forbrugKWhPr100Km))
            throw new ArgumentOutOfRangeException(
                nameof(forbrugKWhPr100Km));

        BatteriKapacitetKWh = batteriKapacitetKWh;
        ForbrugKWhPr100Km = forbrugKWhPr100Km;
    }

    public override double BeregnRækkevidde()
    {
        double energi =
            BatteriKapacitetKWh * BatteriProcent / 100.0;

        return energi / ForbrugKWhPr100Km * 100;
    }

    public override string ToString()
    {
        return $"Elbil: {Registreringsnummer}";
    }
}