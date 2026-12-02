namespace OOP_Opgave.Models;

public class ElVarebil : Koeretoj
{
    public double BatteriKapacitetKWh { get; }
    public double ForbrugKWhPr100Km { get; }
    public double LastKg { get; }

    protected override double BatteriKapacitet => BatteriKapacitetKWh;

    public ElVarebil(string registreringsnummer, int batteriProcent, double kilometerstand,
        double batteriKapacitetKWh, double forbrugKWhPr100Km, double lastKg)
        : base(registreringsnummer, batteriProcent, kilometerstand)
    {
        if (batteriKapacitetKWh <= 0)
            throw new ArgumentOutOfRangeException(nameof(batteriKapacitetKWh));
        if (forbrugKWhPr100Km <= 0)
            throw new ArgumentOutOfRangeException(nameof(forbrugKWhPr100Km));
        if (lastKg < 0)
            throw new ArgumentOutOfRangeException(nameof(lastKg));

        BatteriKapacitetKWh = batteriKapacitetKWh;
        ForbrugKWhPr100Km = forbrugKWhPr100Km;
        LastKg = lastKg;
    }

    public override double BeregnRækkevidde()
    {
        double tilgaengeligEnergi = BatteriKapacitetKWh * BatteriProcent / 100.0;
        double samletForbrug = ForbrugKWhPr100Km + (LastKg / 100.0 * 0.5);
        return tilgaengeligEnergi / samletForbrug * 100.0;
    }

    public override string ToString()
    {
        return $"Elvarebil: {Registreringsnummer}, batteri: {BatteriProcent}%, last: {LastKg:F0} kg, " +
               $"rækkevidde: {BeregnRækkevidde():F1} km, km: {Kilometerstand:F0}";
    }
}
