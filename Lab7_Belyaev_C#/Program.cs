namespace Lab7_Belyaev_C#
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Console.WriteLine("Hello, World!");
            Student pasha_top1 = new Student();
            pasha_top1.name = "Pasha";
            pasha_top1.age = 18;
            pasha_top1.group = "ISP-233";
            pasha_top1.PrintInfo();
            Student vova_top2 = new Student();
            vova_top2.name = "Vova";
            vova_top2.age = 19;
            vova_top2.group = "ISP-233";
            vova_top2.PrintInfo();
            Console.WriteLine($"Студент {pasha_top1.name} совершеннолетний - {pasha_top1.IsAbult()}");*/
            /*Car myCar = new();
            myCar.model = "Toyota";
            Console.WriteLine($"Модель: {myCar.model}");
            myCar.Accelerate(20);*/
            /*Player player = new Player();
            player.TakeDamage(34);
            Console.WriteLine(player.GetHealth());*/
            /*Television tv = new Television();
            tv.SetVolume(50);
            tv.SetVolume(150);*/
            /*BankAccount bankAccount = new BankAccount();
            bankAccount.Deposit(50);
            bankAccount.Withdraw(23);*/
            /*Student anton = new Student();
            anton.PrintInfo();*/
            Person bob = new(68);
            bob.CheckAge();
            Person tom = new(37);
            tom.CheckAge();
            Console.WriteLine(Person.retirementAge);
            Person.retirementAge = 67;
        }
    }

    
}
