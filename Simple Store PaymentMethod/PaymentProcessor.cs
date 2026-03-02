using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentMethod
{
    internal class PaymentProcessor
    {
        public void MakePayment(IPaymentMethod paymentMethod, decimal amount)
        {
            
            Console.WriteLine("--- Transaction Started ---");
            Console.WriteLine(paymentMethod.GetPaymentDetails());
            paymentMethod.ProcessPayment(amount);
            Console.WriteLine("--- Transaction Completed ---\n");
        }
    }
}
