// working with classes

Console.Write("Hi, Welcome! Please enter your name: ");
var name = Console.ReadLine();
Console.WriteLine($"Hello, {name}!");


var candidate = new Details()
{
    Name = "Sam",
    Address = "123 Street",
    Phone = "555-1234",
    City = "Lagos",
    State = "Lagos"
};

var candidate1 = new Details()
{
    Name = "Mercy",
    Address = "up Street",
    Phone = "523-1234",
    City = "Kano",
    State = "Kano"
};

var candidate2 = new Details()
{
    Name = "Helen",
    Address = "123 down Street",
    Phone = "3-555-1234",
    City = "Kaduna",
    State = "Kaduna"
};

//Console.WriteLine($"Name: {candidate.Name}, Address: {candidate.Address}, Phone: {candidate.Phone}, City: {candidate.City} State: {candidate.State}");
//Console.WriteLine($"Name: {candidate1.Name}, Address: {candidate1.Address}, Phone: {candidate1.Phone}, City: {candidate1.City}, State: {candidate1.State}");
//Console.WriteLine($"Name: {candidate2.Name}, Address: {candidate2.Address}, Phone: {candidate2.Phone}, City: {candidate2.City}, State: {candidate2.State}");
//{
//    var mynames = new List<string> { "Mary", "Enny", "Benny", "Kenny" };

//    foreach (var call in mynames)
//    {
//        Console.WriteLine($"my name is {call}");
//            }
//;
//}

candidate.DisplayDetails();
candidate1.DisplayDetails();
candidate2.DisplayDetails();

