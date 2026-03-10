using System;
using System.Collections.Generic;
using System.Text;

namespace Lab7_BankingSystem
{
    class Transaction
    {
        public string accountNumber;
        public string transactionType;
        public double amount;
        public double newBalance;

        // Constructor
        public Transaction(string accNum, string type, double amt, double balance)
        {
            accountNumber = accNum;
            transactionType = type;
            amount = amt;
            newBalance = balance;
        }

        public double deposit(double amt, double currentBalance)
        {
            newBalance = currentBalance + amt;
            return newBalance;
        }

        public double withdraw(double amt, double currentBalance)
        {
            newBalance = currentBalance - amt;
            return newBalance;
        }

        public void displayTransactionInfo()
        {
            Console.WriteLine("Account Number: " + accountNumber);
            Console.WriteLine("Transaction Type: " + transactionType);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("New Balance: " + newBalance);
            Console.WriteLine("");
        }
    }
}
