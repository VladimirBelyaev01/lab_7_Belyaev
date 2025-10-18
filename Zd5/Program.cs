using System.Threading;
using static System.Net.Mime.MediaTypeNames;

namespace Zd5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Character noname = new Character(100, 30);
            Character mag = new Character(30, 100);
            Character lychnick = new Character(200, 100);

            Console.WriteLine("Воин:");
            noname.PrintInfo();
            Console.Write("Атака воина: ");
            noname.Attack();

            Console.WriteLine("Маг:");
            mag.PrintInfo();
            Console.Write("Атака мага: ");
            mag.Attack();

            Console.WriteLine("Лучник:");
            lychnick.PrintInfo();
            Console.Write("Атака лучника: ");
            lychnick.Attack();
        }
    }
}
