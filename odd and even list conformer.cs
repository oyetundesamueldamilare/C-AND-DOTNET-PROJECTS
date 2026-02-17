//odd and even list


var oddNumbers = new List<int> ();
var evenNumbers = new List<int> ();
var primeNumbers = new List<int> ();

Console.Title = "Odd and Even Number List Conformer";
Console.Write("Enter the maximum number: ");
int max = Convert.ToInt32(Console.ReadLine());

for (int i =1; i <=max; i++)
{
    if (i % 2 == 0)
    {
        evenNumbers.Add(i);
    }
    else
    {
        oddNumbers.Add(i);
    }
}

for (int i=2; i <= max; i++)
{
    bool isPrime = true;
    for (int j = 2; j <= Math.Sqrt(i); j++)
    if (i%j == 0)
        {
            isPrime =false;
            break;
        }
    if (isPrime)
    {
        primeNumbers.Add(i);
    }


}

static void Display (List<int>numbers)
{
    foreach (var num in numbers)
    Console.Write($" {num}, ");
    Console.WriteLine ();
    Console.WriteLine ($"The count is: {numbers.Count}");
    Console.WriteLine ();
    Console.WriteLine ();
}

Console.WriteLine ($"The even numbers from 0 to {max} are:");
Display (evenNumbers);
Console.WriteLine ($"The odd numbers from 0 to {max} are:");
Display (oddNumbers);
Console.WriteLine ($"The prime numbers from 0 to {max} are:");
Display (primeNumbers);



// Console.WriteLine($"Odd Number:");
// foreach (var num in oddNumbers)
// {
//         Console.Write($" {num}, ");
// }   

// Console.WriteLine();
// Console.WriteLine($"Even Number:");
// foreach (var num in evenNumbers)
// {
//         Console.Write($" {num}, ");
// }

// Console.WriteLine(oddNumbers.Count);