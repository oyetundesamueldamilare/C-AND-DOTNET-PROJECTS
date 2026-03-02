using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentMethod
{
    internal class BankTransferPayment : IPaymentMethod
    {
        public string BankName { get; set; }
        public string AccountNumber { get; set; }

        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Initiating Bank Transfer of ${amount} via {BankName}.");
        }

        public string GetPaymentDetails()
        {
            return $"Method: Bank Transfer | Bank: {BankName} | Account: {AccountNumber}";
        }
    }
}

