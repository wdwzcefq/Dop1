Animal[] animals = new Animal[6];
animals[0] = new Sheep("Барашек", 5);
animals[1] = new Wolf("Волк", 8);
animals[2] = new Bear("Медведь", 10);
animals[3] = new Cow("Корова", 7);
animals[4] = new Fox("Лиса", 4);
animals[5] = new Sheep("Овечка", 3);

for (int i = 0; i < animals.Length - 1; i++)
{
    for (int j = i + 1; j < animals.Length; j++)
    {
        if (animals[i].FoodAmount < animals[j].FoodAmount ||
           (animals[i].FoodAmount == animals[j].FoodAmount && animals[i].Name.CompareTo(animals[j].Name) > 0))
        {
            Animal temp = animals[i];
            animals[i] = animals[j];
            animals[j] = temp;
        }
    }
}

Console.WriteLine("Список всех животных (по убыванию количества пищи):");
for (int i = 0; i < animals.Length; i++)
{
    Console.WriteLine($"{i + 1}. Имя: {animals[i].Name}, Тип: {animals[i].Type}, Пища: {animals[i].FoodAmount}");
}

Console.WriteLine();
Console.WriteLine("Первые 5 имен животных:");
for (int i = 0;i < animals.Length-1; i++)
{
    Console.WriteLine($"{i + 1}. {animals[i].Name}");
}

Console.WriteLine();
Console.WriteLine("Последние 3 идентификатора животных:");
for (int i = animals.Length - 3; i < animals.Length; i++)
{
    Console.WriteLine($"{i + 1}. Имя: {animals[i].Name}, Тип: {animals[i].Type}, Пища: {animals[i].FoodAmount}");
}

abstract class Animal
{
    public string Name;
    public string Type;
    public int FoodAmount;

    public Animal(string name, string type, int foodAmount)
    {
        Name = name;
        Type = type;
        FoodAmount = foodAmount;
    }

}

class Sheep : Animal
{
    public Sheep(string name, int foodAmount) : base(name, "Травоядное", foodAmount) { }
}

class Wolf : Animal
{
    public Wolf(string name, int foodAmount) : base(name, "Всеядное", foodAmount) { }
}

class Bear : Animal
{
    public Bear(string name, int foodAmount) : base(name, "Всеядное", foodAmount) { }
}

class Cow : Animal
{
    public Cow(string name, int foodAmount) : base(name, "Травоядное", foodAmount) { }
}

class Fox : Animal
{
    public Fox(string name, int foodAmount) : base(name, "Хищник", foodAmount) { }
}