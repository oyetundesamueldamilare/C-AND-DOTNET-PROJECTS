//simple ATM
using System.ComponentModel.DataAnnotations;

int pin = 1234;
decimal balance = 1000000;
bool isRunning = true;
Console.Write("Enter your PIN:");

if ((int.TryParse(Console.ReadLine(), out var userPin)) && userPin == pin)
{
while (isRunning)
{
    Console.WriteLine("\n--------------------ATM------------------\n");
    Console.WriteLine("For balance press 1");
    Console.WriteLine("For withdrawal press 2");
    Console.WriteLine("For deposit press 3");
    Console.WriteLine("For transfer press 4");
    Console.WriteLine("To exit, press 5");

    switch (Console.ReadLine())
    {
        case "1":
            Console.WriteLine($"Your balance is: {balance}");
            break;
        case "2":
            Console.WriteLine("Enter withdrawal amount:");
            decimal withdrawalAmount = Convert.ToDecimal(Console.ReadLine());
            if (withdrawalAmount > balance)
            {
                Console.WriteLine("Insufficient funds.");
            }
            else
            {
                balance -= withdrawalAmount;
                Console.WriteLine($"Withdrawal successful. New balance: {balance}");
            }
            break;
        case "3":
            Console.WriteLine("Enter deposit amount:");
            decimal depositAmount = Convert.ToDecimal(Console.ReadLine());
            balance += depositAmount;
            Console.WriteLine($"Deposit successful. New balance: {balance}");
            break;
        case "4":
             Console.WriteLine("Enter account number");
            if (!long.TryParse(Console.ReadLine(), out var accountNumber) &&  (accountNumber.ToString().Length != 10))
                {
                    Console.WriteLine("Invalid account number.");
                }
                else
                {
                    Console.WriteLine("Enter transfer amount:");
                    decimal transferAmount = Convert.ToDecimal(Console.ReadLine());
                    if (transferAmount > balance)
                    {
                        Console.WriteLine("Insufficient funds.");
                    }
                    else
                    {
                        balance -= transferAmount;
                        Console.WriteLine($"transfer to {accountNumber} successful. New balance: {balance}");
                    } } 
               break;
        case "5":
            isRunning = false;
            Console.WriteLine("Thank you for banking with us. Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid option. Please try again.");
            break;
    }

    Console.WriteLine(); // adds a blank line for readability
}}
else
{
    Console.WriteLine("Incorrect PIN!");
}