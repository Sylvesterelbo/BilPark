namespace BilPark.Core.Models;

public class ElVarebil : Koeretoj
{
    public double BatteriKapacitetKWh { get; }

    public double ForbrugKWhPr100Km { get; }

    public double LastKg { get; }

    protected override double BatteriKapacitet
        => BatteriKapacitetKWh;

    public ElVarebil(
        string registreringsnummer,
        int batteriProcent,
        double kilometerstand,
        double batteriKapacitetKWh,
        double forbrugKWhPr100Km,
        double lastKg)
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

        if (lastKg < 0 || !double.IsFinite(lastKg))
            throw new ArgumentOutOfRangeException(
                nameof(lastKg));

        BatteriKapacitetKWh = batteriKapacitetKWh;
        ForbrugKWhPr100Km = forbrugKWhPr100Km;
        LastKg = lastKg;
    }

    public override double BeregnRækkevidde()
    {
        double energi =
            BatteriKapacitetKWh * BatteriProcent / 100.0;

        double samletForbrug =
            ForbrugKWhPr100Km + (LastKg / 100.0 * 0.5);

        return energi / samletForbrug * 100;
    }

    public override string ToString()
    {
        return $"Elvarebil: {Registreringsnummer}";
    }
}