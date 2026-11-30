public class Weapon
{
    public Func<int, int>? DamageModifier;

    public int Attack(int baseDamage)
    {
        return DamageModifier?.Invoke(baseDamage) ?? baseDamage;
    }
}
