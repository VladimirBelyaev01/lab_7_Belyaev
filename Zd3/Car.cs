public class Car
{
    public string Model;
    public int Speed;
    public int MaxSpeed;

    public Car(string model, int maxSpeed)
    {
        Model = model;
        MaxSpeed = maxSpeed;
        Speed = 0; 
    }

    public void Accelerate(int delta)
    {
        if (delta > 0)
        {
            Speed += delta;
            if (Speed > MaxSpeed)
            {
                Speed = MaxSpeed;
                Console.WriteLine($"Достигнута макс скорость {MaxSpeed} км/ч");
            }
        }
        else
        {
            Console.WriteLine("-_-");
        }
    }

    public void Brake()
    {
        Speed = 0;
        Console.WriteLine("Автомобиль остановился");
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Модель: {Model}, Текущая скорость: {Speed} км/ч");
    }
}

