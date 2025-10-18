class Dice
{
    private int _sides;

    public Dice(int sides = 6)
    {
        _sides = sides;
    }
    public int Roll()
    {
        Random random = new Random();
        return random.Next(1, _sides + 1);
    }

    public string GetDiceInfo()
    {
        return $"{_sides}-гранный кубик";
    }
}