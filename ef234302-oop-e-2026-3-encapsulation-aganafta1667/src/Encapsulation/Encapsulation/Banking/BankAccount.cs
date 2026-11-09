using System;

namespace Encapsulation.Banking
{
    public class BankAccount
    {
        private string _accountNumber = "";
        private string _accountHolder = "";
        private double _balance;
        public string AccountNumber { 
            get {return _accountNumber;}
            set
            {
                if (string.IsNullOrEmpty(value)) _accountNumber = "Unknown";
                else _accountNumber = value;
            }
        }
        public string AccountHolder { 
            get {return _accountHolder;}
            set
            {
                if (string.IsNullOrEmpty(value)) _accountHolder = "Unknown";
                else _accountHolder = value;
            }
        }
        public double Balance { 
            get {return _balance;}
            set
            {
                if (value < 0)_balance = 0.0;
                else _balance = value;
            } 
        }
        public BankAccount (string accountNumber, string accountHolder, double balance)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            Balance = balance;
        }
        public void Deposit (double amount)
        {
            if (amount > 0)
            {
                Balance = Balance + amount;
            }
        }
        public void Withdraw (double amount)
        {
            if (amount > 0 && amount <= _balance)
            {
                Balance = Balance - amount;
            }
        }
        public double GetBalance ()
        {
            return Balance;
        }
    }
}