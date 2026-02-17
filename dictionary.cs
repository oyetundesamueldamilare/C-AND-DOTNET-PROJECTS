//dictionary

using System.Linq.Expressions;

Dictionary<int, string> dict = new Dictionary<int, string>
{
    {1, "One"},
    {2, "Two"},
    {3, "Three"},
    {4, "Four"},
    {5, "Five"}
};

dict.Add(6, "Six");
dict.Add(7, "Seven");

foreach (var item in dict)
{
    Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
}