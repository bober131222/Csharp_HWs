namespace Hw11Generics;

public interface IItem<T>
{
    T Id { get; }
    string Name { get; }
}

public class Weapon : IItem<int>
{
    public int Id { get; }
    public string Name { get; }
    public int Damage { get; }

    public Weapon(int id, string name, int damage)
    {
        Id = id;
        Name = name;
        Damage = damage;
    }
}

public class QuestItem : IItem<string>
{
    public string Id { get; }
    public string Name { get; }

    public QuestItem(string id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Storage<T, I> where T : IItem<I> where I : notnull
{
    private List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T? FindById(I id)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id.Equals(id))
                return _items[i];
        }
        return default;
    }

    public List<T> FindAll(Predicate<T> condition)
    {
        List<T> result = new();
        foreach (var item in _items)
        {
            if (condition(item))
                result.Add(item);
        }
        return result;
    }
}
