using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentMethod
{
    internal class PayPalPayment : IPaymentMethod
    {
        public string EmailAddress { get; set; }

        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Redirecting to PayPal for payment of ${amount}.");
        }

        public string GetPaymentDetails()
        {
            return $"Method: PayPal | Account: {EmailAddress}";
        }
    }
}
