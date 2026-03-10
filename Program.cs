// See https://aka.ms/new-console-template for more information

using Lab7_BankingSystem;

class Program
{
    static void Main(string[] args)
    {
        // 1. Create Customer
        Customer customer = new Customer("C001", "Nuraini", "0123456789");

        // 2. Create BankAccount
        BankAccount account = new BankAccount("A001", "Nuraini", "Saving", 1000);

        // 3. Deposit
        Transaction deposit = new Transaction(account.accountNumber, "Deposit", 500, account.balance);
        account.balance = deposit.deposit(deposit.amount, account.balance);

        // 4. Withdraw
        Transaction withdraw = new Transaction(account.accountNumber, "Withdraw", 200, account.balance);
        account.balance = withdraw.withdraw(withdraw.amount, account.balance);

        // Display Info
        customer.displayCustomerInfo();
        account.displayAccountInfo();
        deposit.displayTransactionInfo();
        withdraw.displayTransactionInfo();
    }
}