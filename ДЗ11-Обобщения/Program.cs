using Hw11Generics;

Console.WriteLine("Задача 1");
Storage<Weapon, int> armory = new();
armory.Add(new Weapon(1, "Меч", 25));
armory.Add(new Weapon(2, "Лук", 15));
armory.Add(new Weapon(3, "Посох", 30));
Weapon? found = armory.FindById(2);
Console.WriteLine(found?.Name);
Console.WriteLine(armory.FindAll(w => w.Damage > 20).Count);
Storage<QuestItem, string> questBag = new();
questBag.Add(new QuestItem("key_01", "Ржавый ключ"));
questBag.Add(new QuestItem("gem_02", "Рубин дракона"));
Console.WriteLine(questBag.FindById("gem_02")?.Name);

Console.WriteLine("\nЗадача 2 (после исправления конструкторов)");
EffectApplier<DamageEffect> damageApplier = new();
damageApplier.CreateAndAdd();
damageApplier.ApplyAll();
EffectApplier<HealEffect> healApplier = new();
healApplier.CreateAndAdd();
healApplier.CreateAndAdd();
Console.WriteLine(healApplier.GetDescriptions().Count);

Console.WriteLine("\nЗадача 3");
MyList<string> items = new();
items.Add("Меч");
items.Add("Лук");
items.Add("Посох");
items.Erase(1);
items[0] = "Щит";
items.Capacity = 8;
Console.WriteLine($"Size = {items.Size}, Capacity = {items.Capacity}");
for (int i = 0; i < items.Size; i++)
    Console.WriteLine(items[i]);
