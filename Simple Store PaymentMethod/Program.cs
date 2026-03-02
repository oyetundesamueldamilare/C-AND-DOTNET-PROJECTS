// See https://aka.ms/new-console-template for more information
using PaymentMethod;

{ 
Console.WriteLine("Hello, there!");

PaymentProcessor processor = new PaymentProcessor();

List<IPaymentMethod> storePayments = new List<IPaymentMethod>
        {
            new CreditCardPayment { CardHolderName = "Jane Doe", CardNumber = "1234567812345678" },
            new BankTransferPayment { BankName = "Global Bank", AccountNumber = "987654321" },
            new PayPalPayment { EmailAddress = "jane.doe@example.com" }
        };


decimal orderAmount = 99.99m;

foreach (var method in storePayments)
{
    processor.MakePayment(method, orderAmount);
}
}    
