public class BankAccount
{
    public string AccountNumber;
    private decimal Balance;

    public BankAccount(string acc, decimal initialBalance = 0)
    {
        this.AccountNumber = acc;
        this.Balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Пополнение: {amount}. Текущий баланс: {Balance}");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Каким образом снять мани?);
        }
        else if (amount > this.Balance)
        {
            Console.WriteLine($"Недостаточно деняк. Текущий баланс: {this.Balance}");
        }
        else
        {
            this.Balance -= amount;
            Console.WriteLine($"Ты потерял  {amount}");
        }
    }

    public void PrintBalance()
    {
        Console.WriteLine($"Текущий баланс: {this.Balance}");
    }
}
