//
public class details
{
    public string name;
    public string address;
    public string phone;
}

details candidate = new()
{ 
    name = "Sam", 
    address = "123 Street", 
    phone = "555-1234" 
};

Console.WriteLine
($"Name: {candidate.name}, Address: {candidate.address}, Phone: {candidate.phone}");