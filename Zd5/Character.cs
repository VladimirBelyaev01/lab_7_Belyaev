class Character
{
    public int Health;
    public int Mana;
    public Character(int health, int mana)
    {
        Health = health;
        Mana = mana;
    }

    public void Attack()
    {
        Console.WriteLine($"бой идет!");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Здоровье: {Health}, Мана: {Mana}");
    }
}