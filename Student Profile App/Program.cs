//Student Profile App

using Student_Profile_App;

var student1 = new Student()
{
    FirstName = "Alice",
    LastName = "Smith",
    StudentId = "S12345",
    Course = "Computer Science",
    Age = 20
};

var student2 = new Student
{
    FirstName = "Bob",
    LastName = "Johnson",
    StudentId = "S67890",
    Course = "Mathematics",
    Age = 22
};

student1.DisplayStudentInfo();
student2.DisplayStudentInfo();
