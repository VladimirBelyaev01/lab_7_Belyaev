namespace Zd4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dice shestigranik = new Dice(); 
            Console.Write($"{shestigranik.GetDiceInfo()}: ");

            for (int i = 0; i < 3; i++)
            {
                Console.Write(shestigranik.Roll());
                if (i < 2) 
                {
                    Console.Write(", "); 
                }
            }

            Console.WriteLine();

            Dice dvenadcatigranik = new Dice(12);
            Console.Write($"{dvenadcatigranik.GetDiceInfo()}: ");

            for (int i = 0; i < 3; i++)
            {
                Console.Write(dvenadcatigranik.Roll());
                if (i < 2)
                {
                    Console.Write(", ");
                }
            }
        }
    }
}
