//Create one mobile phone object

var phone = new MobilePhone
{
    Brand = "Samsung",
    Model = "Galaxy S24",
    StorageGB = 256,
    BatteryPercentage = 85,
    IsPoweredOn = true
};

Console.WriteLine("Phone state BEFORE changes:");
phone.DisplayState();

phone.BatteryPercentage = 40;   
phone.IsPoweredOn = false;      

Console.WriteLine("Phone state AFTER changes:");
phone.DisplayState();

