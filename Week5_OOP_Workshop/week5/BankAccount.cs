using System;

namespace Week5_OOP_Workshop
{
    public class BankAccount
    {
        private string accountNumber;
        private double balance;

        public string AccountNumber
        {
            get { return accountNumber; }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                {
                    balance = value;
                }
                else
                {
                    Console.WriteLine("Balance must be greater than 0.");
                }
            }
        }

        public BankAccount(string accountNumber, double initialBalance = 0)
        {
            this.accountNumber = accountNumber;
            if (initialBalance > 0)
            {
                Balance = initialBalance;
            }
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Deposited: {amount:C}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
                return;
            }

            if (amount > balance)
            {
                Console.WriteLine("Insufficient funds for withdrawal.");
                return;
            }

            Balance -= amount;
            Console.WriteLine($"Withdrawn: {amount:C}");
        }
    }
}