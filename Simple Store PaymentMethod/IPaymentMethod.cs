using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentMethod
{
    internal interface IPaymentMethod
    {
       public  void ProcessPayment (decimal amount);
       public string GetPaymentDetails ();
    }
}
