// //simple data capture and display

// using System.ComponentModel.DataAnnotations;

// var candidate = new Details() 
// {
//     name = Console.ReadLine(),
//     address = Console.ReadLine(),
//     phone = long.TryParse(Console.ReadLine(), out long phone) ? phone : 0
// };

// var candidate1 = new Details() 
// {
//     name = Console.ReadLine(),
//     address = Console.ReadLine(),
//     phone = long.TryParse(Console.ReadLine(), out long phone2) ? phone2 : 0
// };



// var candidate2 = new Details() 
// {

//     name = Console.ReadLine(),
//     address = Console.ReadLine(),
//     phone = long.TryParse(Console.ReadLine(), out long phone1) ? phone1 : 0
// };

// public class NewBaseType
// {
//     public string name;
//     public string address;
//     public long phone;

//     public void Display()
//     {
//         Console.WriteLine($"Name: {name}, Address: {address}, Phone: {phone}");
//     }
// }

// public class Details : NewBaseType
// {
//     public Details()
//     {
//     }
// }

using System;

public class NewBaseType
{
    public string name { get; set; }
    public string address { get; set; }
    public long phone { get; set; }

    public void Display()
    {
        Console.WriteLine($"Name: {name}, Address: {address}, Phone: {phone}");
    }
}

public class Details : NewBaseType
{
    public Details() { }
}

class Program
{
    static void Main()
    {
        var candidate = new Details()
        {
            name = Console.ReadLine(),
            address = Console.ReadLine(),
            phone = long.TryParse(Console.ReadLine(), out long parsedPhone) ? parsedPhone : 0
        };

        candidate.Display();
    }
}