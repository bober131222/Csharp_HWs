internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("Задача 4");
        var timer = new GameTimer(3);
        timer.TimeUp += PrintTimeUp;
        timer.Tick();
        timer.Tick();
        timer.Tick();

        Console.WriteLine("Задача 5");
        var weapon = new Weapon();
        weapon.DamageModifier = dmg => dmg * 2;
        Console.WriteLine(weapon.Attack(10));
        weapon.DamageModifier = dmg => dmg + 5;
        Console.WriteLine(weapon.Attack(10));

        Console.WriteLine("Задача 6");
        var monster = new Monster("Гоблин", 30);
        monster.Died += LogDeath;
        monster.Died += AwardExperience;
        monster.TakeDamage(15);
        monster.TakeDamage(20);

        Console.WriteLine("Задача 7");
        var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        Console.WriteLine(string.Join(", ", Filter(numbers, number => number % 2 == 0)));
        Console.WriteLine(string.Join(", ", Filter(numbers, number => number > 5)));
    }

    private static void PrintTimeUp() => Console.WriteLine("Время вышло!");

    private static void LogDeath(string name) => Console.WriteLine($"[Лог] Монстр {name} убит");

    private static void AwardExperience(string name) => Console.WriteLine($"[Опыт] +50 за {name}");

    private static List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        var result = new List<int>();
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                result.Add(number);
            }
        }

        return result;
    }
}
