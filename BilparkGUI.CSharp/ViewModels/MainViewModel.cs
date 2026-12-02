using System;
using System.Linq;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

using Avalonia.Threading;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using BilPark.Core.Models;
using BilPark.Core.Interfaces;
using BilPark.Core.Repositories;
using BilPark.Core.Services;

namespace BilparkGUI.CSharp.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // Repository

    private readonly IRepository<Koeretoj> repository =
        new GenericRepository<Koeretoj>(
            k => k.Registreringsnummer);

    // Services

    private readonly OvervaagningService overvaagning =
        new();

    private readonly SimulationService simulation =
        new();

    private readonly BilparkService bilparkService =
        new();

    private CancellationTokenSource? cancellationTokenSource;

    // Køretøjspark

    public ObservableCollection<Koeretoj> Koeretoejer
    {
        get;
    } = new();

    public ObservableCollection<string> Advarsler
    {
        get;
    } = new();

    public string[] Koeretojstyper { get; } =
    {
        "Elbil",
        "Elvarebil"
    };

    // Inputfelter

    [ObservableProperty]
    private string registreringsnummer = "";

    [ObservableProperty]
    private string batteriProcent = "100";

    [ObservableProperty]
    private string kilometerstand = "0";

    [ObservableProperty]
    private string batteriKapacitet = "75";

    [ObservableProperty]
    private string forbrug = "18";

    [ObservableProperty]
    private string lastKg = "0";

    [ObservableProperty]
    private string valgtType = "Elbil";

    [ObservableProperty]
    private Koeretoj? valgtKoeretoj;

    // Status

    [ObservableProperty]
    private string fejlbesked = "";

    [ObservableProperty]
    private string statusbesked = "Systemet er klar.";

    [ObservableProperty]
    private string raekkeviddeResultat =
        "Vælg et køretøj.";

    [ObservableProperty]
    private string statusFarve = "#22C55E";

    [ObservableProperty]
    private bool overvaagningAktiv;

    [ObservableProperty]
    private bool simulationAktiv;

    [ObservableProperty]
    private int antalKoeretoejer;

    [ObservableProperty]
    private double gennemsnitBatteri;

    [ObservableProperty]
    private int kritiskeKoeretoejer;

    [ObservableProperty]
    private int samletForbrug;

    public bool ErElVarebil =>
        ValgtType == "Elvarebil";

    public bool KanRedigere =>
        !SimulationAktiv;

    // Constructor

    public MainViewModel()
    {
        // Callback og lambda-udtryk

        overvaagning.Advarsel += besked =>
        {
            if (!Advarsler.Contains(besked))
                Advarsler.Insert(0, besked);

            Statusbesked = besked;
            StatusFarve = "#EF4444";
        };

        // Testdata

        repository.Tilfoej(
            new ElBil(
                "AB12345",
                85,
                25000,
                75,
                18));

        repository.Tilfoej(
            new ElVarebil(
                "CD54321",
                18,
                42000,
                100,
                24,
                500));

        repository.Tilfoej(
            new ElBil(
                "EF98765",
                65,
                18000,
                60,
                16));

        OpdaterListe();
    }

    // Property events

    partial void OnValgtTypeChanged(string value)
    {
        OnPropertyChanged(nameof(ErElVarebil));
    }

    partial void OnSimulationAktivChanged(bool value)
    {
        OnPropertyChanged(nameof(KanRedigere));
    }

    partial void OnValgtKoeretojChanged(Koeretoj? value)
    {
        RaekkeviddeResultat =
            value == null
                ? "Vælg et køretøj."
                : $"Valgt: {value.Registreringsnummer}";
    }

    // OPGAVE 1
    // Opret køretøj og exception handling

    [RelayCommand]
    private void OpretKoeretoj()
    {
        if (SimulationAktiv)
            return;

        try
        {
            Fejlbesked = "";

            string id = Registreringsnummer
                .Trim()
                .ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException(
                    "Indtast et registreringsnummer.");
            }

            if (repository.HentAlle().Any(
                k => k.Registreringsnummer == id))
            {
                throw new ArgumentException(
                    "Registreringsnummeret findes allerede.");
            }

            if (!int.TryParse(
                BatteriProcent,
                out int batteri))
            {
                throw new FormatException(
                    "Batteriprocent skal være et helt tal.");
            }

            if (!double.TryParse(
                Kilometerstand,
                out double km))
            {
                throw new FormatException(
                    "Kilometerstand skal være et tal.");
            }

            if (!double.TryParse(
                BatteriKapacitet,
                out double kapacitet))
            {
                throw new FormatException(
                    "Batterikapacitet skal være et tal.");
            }

            if (!double.TryParse(
                Forbrug,
                out double energiForbrug))
            {
                throw new FormatException(
                    "Forbrug skal være et tal.");
            }

            Koeretoj nytKoeretoj;

            if (ValgtType == "Elvarebil")
            {
                if (!double.TryParse(
                    LastKg,
                    out double last))
                {
                    throw new FormatException(
                        "Last skal være et tal.");
                }

                nytKoeretoj = new ElVarebil(
                    id,
                    batteri,
                    km,
                    kapacitet,
                    energiForbrug,
                    last);
            }
            else
            {
                nytKoeretoj = new ElBil(
                    id,
                    batteri,
                    km,
                    kapacitet,
                    energiForbrug);
            }

            repository.Tilfoej(nytKoeretoj);

            Koeretoejer.Add(nytKoeretoj);

            Registreringsnummer = "";

            Statusbesked =
                $"Køretøj {id} blev oprettet.";

            StatusFarve = "#22C55E";

            OpdaterStatistik();
            KontrollerOvervaagning();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Fejlbesked = ex.Message;
        }
        catch (FormatException ex)
        {
            Fejlbesked = ex.Message;
        }
        catch (ArgumentException ex)
        {
            Fejlbesked = ex.Message;
        }
    }

    // Slet køretøj

    [RelayCommand]
    private void SletKoeretoj()
    {
        if (SimulationAktiv)
            return;

        if (ValgtKoeretoj == null)
        {
            Fejlbesked =
                "Du skal vælge et køretøj først.";

            return;
        }

        Koeretoj koeretoj = ValgtKoeretoj;

        repository.Slet(
            koeretoj.Registreringsnummer);

        Koeretoejer.Remove(koeretoj);

        Statusbesked =
            $"{koeretoj.Registreringsnummer} blev slettet.";

        StatusFarve = "#22C55E";

        ValgtKoeretoj = null;
        Fejlbesked = "";

        OpdaterStatistik();
        KontrollerOvervaagning();
    }

    // OPGAVE 2
    // Polymorf rækkeviddeberegning

    [RelayCommand]
    private void BeregnRaekkevidde()
    {
        if (ValgtKoeretoj == null)
        {
            Fejlbesked =
                "Du skal vælge et køretøj først.";

            return;
        }

        double raekkevidde =
            ValgtKoeretoj.BeregnRækkevidde();

        RaekkeviddeResultat =
            $"{ValgtKoeretoj.Registreringsnummer}: " +
            $"{raekkevidde:F2} km";

        Fejlbesked = "";
    }

    // OPGAVE 3
    // Repository og ObservableCollection

    private void OpdaterListe()
    {
        Koeretoejer.Clear();

        foreach (Koeretoj k in repository.HentAlle())
        {
            Koeretoejer.Add(k);
        }

        OpdaterStatistik();
    }

    private void OpdaterStatistik()
    {
        AntalKoeretoejer = Koeretoejer.Count;

        GennemsnitBatteri =
            Koeretoejer.Count == 0
                ? 0
                : Math.Round(
                    Koeretoejer.Average(
                        k => k.BatteriProcent), 1);

        KritiskeKoeretoejer =
            Koeretoejer.Count(
                k => k.BatteriProcent < 15);

        SamletForbrug =
            bilparkService.SamletEnergiforbrug;
    }

    // OPGAVE 4
    // Callbacks og lambda

    [RelayCommand]
    private void StartOvervaagning()
    {
        OvervaagningAktiv = true;

        Statusbesked = "Overvågning er aktiv.";

        StatusFarve = "#22C55E";

        KontrollerOvervaagning();
    }

    [RelayCommand]
    private void StopOvervaagning()
    {
        OvervaagningAktiv = false;

        Statusbesked = "Overvågning er stoppet.";

        StatusFarve = "#EAB308";
    }

    private void KontrollerOvervaagning()
    {
        if (!OvervaagningAktiv)
            return;

        Statusbesked =
            "Overvågning aktiv – ingen kritiske køretøjer.";

        StatusFarve = "#22C55E";

        overvaagning.KontrollerBatteri(
            Koeretoejer,
            k => k.BatteriProcent < 15);
    }

    [RelayCommand]
    private void RydAdvarsler()
    {
        Advarsler.Clear();
    }

    // OPGAVE 5
    // Async, Task og Dispatcher

    [RelayCommand]
    private async Task StartSimulation()
    {
        if (SimulationAktiv)
            return;

        if (Koeretoejer.Count == 0)
        {
            Fejlbesked =
                "Der er ingen køretøjer at simulere.";

            return;
        }

        Fejlbesked = "";

        SimulationAktiv = true;

        Statusbesked = "Simulation kører...";

        StatusFarve = "#818CF8";

        cancellationTokenSource =
            new CancellationTokenSource();

        try
        {
            await simulation.StartSimulationAsync(
                repository.HentAlle(),

                async koeretoj =>
                {
                    bilparkService.RegistrerEnergiforbrug(1);

                    await Dispatcher.UIThread.InvokeAsync(
                        () =>
                        {
                            koeretoj.OpdaterBatteriVisning();

                            OpdaterStatistik();

                            KontrollerOvervaagning();

                            if (ValgtKoeretoj == koeretoj)
                            {
                                RaekkeviddeResultat =
                                    $"{koeretoj.Registreringsnummer}: " +
                                    $"{koeretoj.Raekkevidde:F2} km";
                            }
                        });
                },

                cancellationTokenSource.Token);

            Statusbesked = "Simulation afsluttet.";

            StatusFarve = "#22C55E";
        }
        catch (OperationCanceledException)
        {
            Statusbesked = "Simulation stoppet.";

            StatusFarve = "#EAB308";
        }
        catch (Exception ex)
        {
            Fejlbesked = ex.Message;
        }
        finally
        {
            SimulationAktiv = false;

            cancellationTokenSource?.Dispose();

            cancellationTokenSource = null;

            KontrollerOvervaagning();
        }
    }

    [RelayCommand]
    private void StopSimulation()
    {
        cancellationTokenSource?.Cancel();
    }
}