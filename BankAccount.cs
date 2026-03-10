using System;
using System.Collections.Generic;
using System.Text;

namespace Lab7_BankingSystem
{
    class BankAccount
    {
        public string accountNumber;
        public string accountHolderName;
        public string accountType;
        public double balance;

    //Constructor
        public BankAccount(string accNum, string accHolder, string accType, double bal)
        {
            accountNumber = accNum;
            accountHolderName = accHolder;
            accountType = accType;
            balance = bal;
        }

    //Method display account info
        public void displayAccountInfo()
        {
            Console.WriteLine("Account Number: " + accountNumber);
            Console.WriteLine("Account Holder: " + accountHolderName);
            Console.WriteLine("Account Type: " + accountType);
            Console.WriteLine("Balance: " + balance);
            Console.WriteLine("");
        }
    }
}
