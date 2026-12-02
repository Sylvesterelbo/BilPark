namespace OOP_Opgave.Interfaces;

public interface IRepository<T>
{
    void Tilfoej(T item);
    List<T> HentAlle();
    void Slet(string id);
    List<T> Filtrer(Func<T, bool> kriterie);
}
