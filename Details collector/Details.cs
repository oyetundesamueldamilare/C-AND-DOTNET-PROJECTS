using System;
using System.Collections.Generic;


public class Details
{
    public string Name;
    public string Address;
    public string City;
    public string State;
    public string Phone;

public void DisplayDetails()
    {
        Console.WriteLine($" Name: {Name}\n Address: {Address}\n City: {City}\n State: {State}\n Phone: {Phone}");
    }
}
