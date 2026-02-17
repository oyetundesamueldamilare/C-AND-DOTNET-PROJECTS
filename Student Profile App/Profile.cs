using System;
using System.Collections.Generic;
using System.Text;

namespace Student_Profile_App
{
    public class Student
        {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }
        public string StudentId { get; set; }
        public string Course { get; set; }
        
        public void DisplayStudentInfo()
        {
            Console.WriteLine($"Name: {FirstName} {LastName}");
            Console.WriteLine($"ID: {StudentId}");
            Console.WriteLine($"Course: {Course}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine();
        }
    }

}

