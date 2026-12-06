using System;

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("ACC-1001");

        Console.WriteLine($"Account Number: {account.AccountNumber}");
        account.Deposit(500);
        account.Withdraw(150);
        Console.WriteLine($"Remaining Balance: {account.Balance:F2}");
    }
}