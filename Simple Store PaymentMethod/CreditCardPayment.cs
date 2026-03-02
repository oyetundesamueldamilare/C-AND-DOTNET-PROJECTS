using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentMethod
{
    internal class CreditCardPayment : IPaymentMethod
    {
        public string CardHolderName { get; set; }
        public string CardNumber { get; set; }

        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing Credit Card payment of ${amount} for {CardHolderName}.");
        }
                public string GetPaymentDetails()
        {
            return $" Payment Method: Credit Card | Holder: {CardHolderName} | Card: ****{CardNumber.Substring(CardNumber.Length - 4)}";
        }
    }
}

