//password confirmation

Console.Write("Enter your password: ");
string password = Console.ReadLine();
Console.Write("Confirm your password: ");
string confirmPassword = Console.ReadLine();

if (password.Length > 6)
{
    if (password.Equals(confirmPassword))
    {
        Console.WriteLine("Password confirmed.");
    }
    else
    {

        int again = 1;
        while (again <= 3)
        {
            Console.Write("Passwords do not match. Please re-enter your password: ");
            password = Console.ReadLine();
            Console.Write("Confirm your password: ");
            confirmPassword = Console.ReadLine();

            if (password.Equals(confirmPassword))
            {
                Console.WriteLine("Password confirmed.");
                break;
            }
            again++;
        }
        if (again > 3) 
        { 
            Console.WriteLine("You have exceeded the maximum number of attempts.");
        }
    }
}
else
{
    Console.WriteLine("Password must be longer than 6 characters.");
}

