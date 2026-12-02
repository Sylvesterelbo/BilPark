using System.Globalization;
using BilPark.Core.Models;
using BilPark.Core.Interfaces;
using BilPark.Core.Repositories;
using BilPark.Core.Services;

namespace OOP_Opgave;

internal class Program
{
    private static readonly CancellationTokenSource stopSimulation = new();
    private static readonly List<Task> simulations = new();
    private static readonly BilparkService bilparkService = new();

    private static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        IRepository<Koeretoj> repository =
            new GenericRepository<Koeretoj>(koeretoj => koeretoj.Registreringsnummer); 
    

        // Eksempeldata, så programmet kan prøves med det samme.
        repository.Tilfoej(new ElBil("AB12345", 80, 12500, 75, 17));
        repository.Tilfoej(new ElVarebil("CD54321", 12, 32000, 90, 22, 500));

        var overvågning = new OvervaagningService();
        overvågning.Advarsel += besked => Console.WriteLine($"{besked} ");

        bool koerer = true;
        while (koerer)
        {
            VisMenu();
            Console.Write("Vælg: ");
            string? valg = Console.ReadLine();

            try
            {
                switch (valg)
                {
                    case "1":
                        OpretElbil(repository);
                        break;
                    case "2":
                        OpretElvarebil(repository);
                        break;
                    case "3":
                        VisAlle(repository);
                        break;
                    case "4":
                        Soeg(repository);
                        break;
                    case "5":
                        Filtrer(repository);
                        break;
                    case "6":
                        overvågning.KontrollerBatteri(repository.HentAlle(), k => k.BatteriProcent < 15);
                        Console.WriteLine("Batterikontrol gennemført.");
                        break;
                    case "7":
                        BeregnLadetid(repository);
                        break;
                    case "8":
                        StartBatteriSimulation(repository);
                        break;
                    case "9":
                        await VisEnergiforbrugDemo();
                        break;
                    case "0":
                        koerer = false;
                        break;
                    default:
                        Console.WriteLine("Ugyldigt valg.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException or FormatException or OverflowException)
            {
                Console.WriteLine($"Fejl: {ex.Message}");
            }
        }

        stopSimulation.Cancel();
        try
        {
            await Task.WhenAll(simulations);
        }
        catch (OperationCanceledException)
        {
            // Forventet, når programmet lukker.
        }

        stopSimulation.Dispose();
        Console.WriteLine("Programmet er afsluttet.");
    }

    private static void VisMenu()
    {
        Console.WriteLine("\n===== ELBILSPARK =====");
        Console.WriteLine("1. Opret elbil");
        Console.WriteLine("2. Opret elvarebil");
        Console.WriteLine("3. Vis alle køretøjer");
        Console.WriteLine("4. Søg efter registreringsnummer");
        Console.WriteLine("5. Filtrer køretøjer med batteri over 70%");
        Console.WriteLine("6. Kontroller batteri og vis advarsler under 15%");
        Console.WriteLine("7. Beregn ladetid");
        Console.WriteLine("8. Start batterisimulation (1% falder hvert 2. sekund)");
        Console.WriteLine("9. Kør multithreading-demo med fælles tæller");
        Console.WriteLine("0. Afslut");
    }

    private static void OpretElbil(IRepository<Koeretoj> repository)
    {
        Console.Write("Registreringsnummer: ");
        string reg = LaesTekst();
        int batteri = LaesInt("Batteri procent (0-100): ");
        double km = LaesDouble("Kilometerstand: ");
        double kapacitet = LaesDouble("Batterikapacitet i kWh: ");
        double forbrug = LaesDouble("Forbrug i kWh pr. 100 km: ");

        repository.Tilfoej(new ElBil(reg, batteri, km, kapacitet, forbrug));
        Console.WriteLine("Elbil oprettet.");
    }

    private static void OpretElvarebil(IRepository<Koeretoj> repository)
    {
        Console.Write("Registreringsnummer: ");
        string reg = LaesTekst();
        int batteri = LaesInt("Batteri procent (0-100): ");
        double km = LaesDouble("Kilometerstand: ");
        double kapacitet = LaesDouble("Batterikapacitet i kWh: ");
        double forbrug = LaesDouble("Forbrug i kWh pr. 100 km: ");
        double last = LaesDouble("Last i kg: ");

        repository.Tilfoej(new ElVarebil(reg, batteri, km, kapacitet, forbrug, last));
        Console.WriteLine("Elvarebil oprettet.");
    }

    private static void VisAlle(IRepository<Koeretoj> repository)
    {
        List<Koeretoj> koeretoejer = repository.HentAlle();
        if (koeretoejer.Count == 0)
        {
            Console.WriteLine("Der er ingen køretøjer.");
            return;
        }

        foreach (Koeretoj koeretoj in koeretoejer)
            Console.WriteLine(koeretoj);
    }

    private static void Soeg(IRepository<Koeretoj> repository)
    {
        Console.Write("Indtast registreringsnummer: ");
        string reg = LaesTekst();
        Koeretoj? fundet = repository.HentAlle()
            .FirstOrDefault(k => k.Registreringsnummer.Equals(reg, StringComparison.OrdinalIgnoreCase));

        Console.WriteLine(fundet is null ? "Køretøjet blev ikke fundet." : fundet.ToString());
    }

    private static void Filtrer(IRepository<Koeretoj> repository)
    {
        // Lambda og LINQ: udvælger alle med mere end 70% batteri.
        List<Koeretoj> resultat = repository.Filtrer(k => k.BatteriProcent > 70);
        foreach (Koeretoj koeretoj in resultat)
            Console.WriteLine(koeretoj);

        if (resultat.Count == 0)
            Console.WriteLine("Ingen køretøjer matcher filteret.");
    }

    private static void BeregnLadetid(IRepository<Koeretoj> repository)
    {
        Console.Write("Registreringsnummer: ");
        string reg = LaesTekst();
        Koeretoj? koeretoj = repository.HentAlle()
            .FirstOrDefault(k => k.Registreringsnummer.Equals(reg, StringComparison.OrdinalIgnoreCase));

        if (koeretoj is null)
        {
            Console.WriteLine("Køretøjet blev ikke fundet.");
            return;
        }

        double ladeEffekt = LaesDouble("Ladeeffekt i kW: ");
        double temperatur = LaesDouble("Temperatur i grader: ");
        Console.WriteLine($"Ladetid: {koeretoj.BeregnLadetid(ladeEffekt, temperatur):F2} timer.");
        Console.WriteLine($"Ved standardtemperatur: {koeretoj.BeregnLadetid(ladeEffekt):F2} timer.");
    }

    private static void StartBatteriSimulation(IRepository<Koeretoj> repository)
    {
        List<Koeretoj> koeretoejer = repository.HentAlle();
        foreach (Koeretoj koeretoj in koeretoejer)
        {
            Task task = Task.Run(async () =>
            {
                while (!stopSimulation.Token.IsCancellationRequested && koeretoj.BatteriProcent > 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(2), stopSimulation.Token);
                    if (koeretoj.BatteriProcent > 0)
                        koeretoj.BatteriProcent--;

                    Console.WriteLine($"[Simulation] {koeretoj.Registreringsnummer}: {koeretoj.BatteriProcent}%");
                }
            }, stopSimulation.Token);

            simulations.Add(task);
        }

        Console.WriteLine("Simulation startet for alle køretøjer. Du kan stadig bruge menuen.");
    }

    private static async Task VisEnergiforbrugDemo()
    {
        Console.WriteLine("Starter 10 tasks, som hver registrerer 1 enhed energiforbrug...");
        Task[] tasks = Enumerable.Range(0, 10)
            .Select(_ => Task.Run(async () =>
            {
                await Task.Delay(100);
                bilparkService.RegistrerEnergiforbrug(1);
            }))
            .ToArray();

        await Task.WhenAll(tasks);
        Console.WriteLine($"Samlet energiforbrug (beskyttet med lock): {bilparkService.SamletEnergiforbrug}");
    }

    private static string LaesTekst()
    {
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Feltet må ikke være tomt.");
        return input.Trim();
    }

    private static int LaesInt(string prompt)
    {
        Console.Write(prompt);
        if (!int.TryParse(Console.ReadLine(), out int result))
            throw new FormatException("Indtast et heltal.");
        return result;
    }

    private static double LaesDouble(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Replace(',', '.');
        if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
            throw new FormatException("Indtast et tal.");
        return result;
    }
}
