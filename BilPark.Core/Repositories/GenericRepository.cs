using BilPark.Core.Interfaces;

namespace BilPark.Core.Repositories;

public class GenericRepository<T> : IRepository<T>
{
    private readonly List<T> items = new();

    private readonly object laas = new();

    private readonly Func<T, string> getId;

    public GenericRepository(Func<T, string> getId)
    {
        this.getId = getId;
    }

    public void Tilfoej(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        lock (laas)
        {
            items.Add(item);
        }
    }

    public List<T> HentAlle()
    {
        lock (laas)
        {
            return items.ToList();
        }
    }

    public void Slet(string id)
    {
        lock (laas)
        {
            items.RemoveAll(item => getId(item) == id);
        }
    }

    public List<T> Filtrer(Func<T, bool> kriterie)
    {
        return HentAlle().Where(kriterie).ToList();
    }
}