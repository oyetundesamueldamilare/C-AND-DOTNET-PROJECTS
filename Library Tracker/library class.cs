namespace Library_Tracker
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public bool IsBorrowed { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Borrowed: {IsBorrowed}");
            Console.WriteLine();
        }
        public void Available()
        {
            if (IsBorrowed)
            {
                Console.WriteLine($"The book '{Title}' is currently borrowed.");
            }
            else
            {
                Console.WriteLine($"The book '{Title}' is available.");
            }
        }
    }
}