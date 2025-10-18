namespace Zd3
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Tesla Model S", 150);
            car.PrintInfo();
            Console.WriteLine("Разгоняем авто:");
            car.Accelerate(120);
            car.PrintInfo();
            car.Brake();
            car.PrintInfo();
        }
    }
}
