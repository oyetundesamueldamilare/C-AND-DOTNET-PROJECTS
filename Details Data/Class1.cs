using System;
using System.Collections.Generic;
using System.Text;

namespace Details_Data
{
    public class Details
    {
        public string name { get; set; }
        public string address { get; set; }
        public long phone { get; set; }

        // Method to request details from the user
        public void CaptureDetails()
        {
            Console.Write("Enter Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Address: ");
            address = Console.ReadLine();

            Console.Write("Enter Phone Number: ");
            if (long.TryParse(Console.ReadLine(), out long parsedPhone))
            {
                phone = parsedPhone;
            }
            else
            {
                phone = 0; // fallback if invalid input
                Console.WriteLine("Invalid phone number entered. Defaulting to 0.");
            }
        }

        // Method to display details
        public void Display()
        {
            Console.WriteLine($"Name: {name}, Address: {address}, Phone: {phone}");
        }
    }
}