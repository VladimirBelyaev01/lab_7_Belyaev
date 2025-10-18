namespace Zd2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount("12345");
            account.Deposit(1000);
            account.Withdraw(500);
            account.PrintBalance();
        }
    }
}
