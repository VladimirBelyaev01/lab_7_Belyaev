namespace Zd1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book knijka1 = new Book();
            Book knijka2 = new Book("Война и мир", "Толстой", 1869, true);
            knijka1.PrintInfo();
            knijka2.PrintInfo();
        }
    }
}
