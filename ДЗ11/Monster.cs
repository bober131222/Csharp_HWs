public class Monster
{
    public readonly string Name;
    private int HP;

    public event Action<string>? Died;

    public Monster(string name, int hp)
    {
        Name = name;
        HP = Math.Max(0, hp);
    }

    public void TakeDamage(int damage)
    {
        if (HP == 0 || damage <= 0)
        {
            return;
        }

        HP = Math.Max(0, HP - damage);
        if (HP == 0)
        {
            Died?.Invoke(Name);
        }
    }
}
