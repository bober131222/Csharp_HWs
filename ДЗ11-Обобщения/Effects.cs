namespace Hw11Generics;

public abstract class GameEffect
{
    public abstract string Description { get; }
    public abstract void Apply();
}

public class DamageEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Урон {Amount}";
    public DamageEffect() : this(0) { }
    public DamageEffect(int amount) => Amount = amount;
    public override void Apply() => Console.WriteLine($"Нанесён урон: {Amount}");
}

public class HealEffect : GameEffect
{
    public int Amount { get; }
    public override string Description => $"Лечение {Amount}";
    public HealEffect() : this(0) { }
    public HealEffect(int amount) => Amount = amount;
    public override void Apply() => Console.WriteLine($"Восстановлено: {Amount}");
}

public class EffectApplier<T> where T : GameEffect, new()
{
    private List<T> _effects = new();

    public T CreateAndAdd()
    {
        T effect = new T();
        _effects.Add(effect);
        return effect;
    }

    public void ApplyAll()
    {
        foreach (var effect in _effects)
            effect.Apply();
    }

    public List<string> GetDescriptions()
    {
        List<string> result = new();
        foreach (var effect in _effects)
            result.Add(effect.Description);
        return result;
    }
}
