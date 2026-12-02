using BilPark.Core.Models;

namespace BilPark.Core.Services;

public class SimulationService
{
    public async Task StartSimulationAsync(
        IEnumerable<Koeretoj> koeretoejer,
        Func<Koeretoj, Task> opdaterUI,
        CancellationToken token)
    {
        Task[] tasks = koeretoejer
            .Select(k => Task.Run(
                () => SimulerKoeretojAsync(
                    k,
                    opdaterUI,
                    token),
                token))
            .ToArray();

        await Task.WhenAll(tasks);
    }

    private async Task SimulerKoeretojAsync(
        Koeretoj koeretoj,
        Func<Koeretoj, Task> opdaterUI,
        CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await Task.Delay(2000, token);

            bool batteriReduceret =
                koeretoj.ReducerBatteri();

            if (!batteriReduceret)
                break;

            await opdaterUI(koeretoj);

            if (koeretoj.BatteriProcent == 0)
                break;
        }
    }
}