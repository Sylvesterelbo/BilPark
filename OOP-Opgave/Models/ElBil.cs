namespace OOP_Opgave.Models;

public class ElBil : Koeretoj
{
    public double BatteriKapacitetKWh { get; }
    public double ForbrugKWhPr100Km { get; }

    protected override double BatteriKapacitet => BatteriKapacitetKWh;

    public ElBil(string registreringsnummer, int batteriProcent, double kilometerstand,
        double batteriKapacitetKWh, double forbrugKWhPr100Km)
        : base(registreringsnummer, batteriProcent, kilometerstand)
    {
        if (batteriKapacitetKWh <= 0)
            throw new ArgumentOutOfRangeException(nameof(batteriKapacitetKWh));
        if (forbrugKWhPr100Km <= 0)
            throw new ArgumentOutOfRangeException(nameof(forbrugKWhPr100Km));

        BatteriKapacitetKWh = batteriKapacitetKWh;
        ForbrugKWhPr100Km = forbrugKWhPr100Km;
    }

    public override double BeregnRækkevidde()
    {
        double tilgaengeligEnergi = BatteriKapacitetKWh * BatteriProcent / 100.0;
        return tilgaengeligEnergi / ForbrugKWhPr100Km * 100.0;
    }

    public override string ToString()
    {
        return $"Elbil: {Registreringsnummer}, batteri: {BatteriProcent}%, " +
               $"rækkevidde: {BeregnRækkevidde():F1} km, km: {Kilometerstand:F0}";
    }
}
