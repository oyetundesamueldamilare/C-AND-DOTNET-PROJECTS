//using System;

//public class NewBaseType
//{
//    public string name { get; set; }
//    public string address { get; set; }
//    public long phone { get; set; }

//    public void Display()
//    {
//        Console.WriteLine($"Name: {name}, Address: {address}, Phone: {phone}");
//    }
//}

//public class Details : NewBaseType
//{
//    public Details() { }
//}

//class Program
//{
//    static void Main()
//    {
//        var candidate = new Details()
//        {
//            Console.Write("Enter name: ");
//            name = Console.ReadLine();
//            Console.Write("Enter address: ");
//            address = Console.ReadLine();
//            Console.Write("Enter phone number: ");
//            phone = (long.TryParse(Console.ReadLine(), out long parsedPhone) ? parsedPhone : 0);
//        }

//        candidate.Display();
//    }
//}

using Details_Data;
using System;



class Program
{
    static void Main()
    {
        var candidate = new Details();
        candidate.CaptureDetails();   // request input from user
        candidate.Display();          // show the captured details

        if (candidate.name == "Samuel")
        {
            Console.WriteLine("Welcome, Sammy");
        }
    }
}

