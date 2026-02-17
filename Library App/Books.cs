using System;

namespace Library_App
{
    internal class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public bool IsAvailable { get; private set; }

        // Proper constructor
        public Book(string title, string author, string isbn, bool isAvailable = true)
        {
            Title = title;
            Author = author;
            ISBN = isbn;
            IsAvailable = isAvailable;
        }

        // Request a book
        public string RequestBook()
        {
            if (IsAvailable)
            {
                    return "You can have the book.";
            }
            else
            {
                return "Sorry, this book is currently unavailable.";
            }
        }

        // Return a book
        public string ReturnBook()
        {
            if (!IsAvailable)
            {
                IsAvailable = true;
                return "Book returned successfully. It is now available for others.";
            }
            else
            {
                return "This book was not borrowed.";
            }
        }
    }
}