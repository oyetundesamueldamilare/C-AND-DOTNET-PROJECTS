public class MobilePhone
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int StorageGB { get; set; }
    public int BatteryPercentage { get; set; }
    public bool IsPoweredOn { get; set; }

    public void DisplayState()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Storage: {StorageGB} GB");
        Console.WriteLine($"Battery: {BatteryPercentage}%");
        Console.WriteLine($"Powered On: {IsPoweredOn}");
        Console.WriteLine("-----------------------------");
    }
}