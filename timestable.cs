//timestable

Console.Write("Enter a number: ");
int num = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("MULTIPLICATION TABLE FOR {0}", num );

// for (var i =1; i <= 12; i+=1)
// {
// Console.WriteLine("{0} x {1} = {2}", num, i, num * i);
// }

int i = 1;
while (i <= 12)
{
         Console.WriteLine("{0} x {1} = {2}", num, i, num * i);
      i++;
}
