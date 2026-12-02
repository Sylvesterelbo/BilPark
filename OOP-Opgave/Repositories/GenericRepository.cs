using OOP_Opgave.Interfaces;

namespace OOP_Opgave.Repositories;

public class GenericRepository<T> : IRepository<T>
{
    private readonly List<T> items = new();
    private readonly Func<T, string> getId;

    public GenericRepository(Func<T, string> getId)
    {
        this.getId = getId ?? throw new ArgumentNullException(nameof(getId));
    }

    public void Tilfoej(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        items.Add(item);
    }

    public List<T> HentAlle()
    {
        // Returnerer en kopi, så kaldende kode ikke kan ændre den interne liste direkte.
        return items.ToList();
    }

    public void Slet(string id)
    {
        items.RemoveAll(item => getId(item) == id);
    }

    public List<T> Filtrer(Func<T, bool> kriterie)
    {
        return items.Where(kriterie).ToList();
    }
}
