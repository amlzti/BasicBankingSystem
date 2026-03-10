using System;
using System.Collections.Generic;
using System.Text;

namespace Lab7_BankingSystem
{
    class Customer
    {
        private string customerID;
        private string customerName;
        private string phoneNumber;

        //Constructor
        public Customer(string id, string name, string phone)
        {
            customerID = id;
            customerName = name;
            phoneNumber = phone;
        }

        //Getters
        public string getCustomerID() { return customerID; }
        public string getCustomerName() { return customerName; }
        public string getPhoneNumber() { return phoneNumber; }

        //Setter
        public void setCostumerID(string id) { customerID = id; }
        public void setCostumerName(string name) { customerName = name; }

        public void setPhoneNumber(string phone) { phoneNumber = phone; }

        //Display info
        public void displayCustomerInfo()
        {
            Console.WriteLine("Customer ID: " + customerID);
            Console.WriteLine("Customer Name: " + customerName);
            Console.WriteLine("Phone Number: " + phoneNumber);
            Console.WriteLine("");
        }
    }

}
