//library project

using Library_App;

Book book1 = new Book("1984", "George Orwell", "123456789", false);

Console.WriteLine(book1.RequestBook()); // "You can have the book."
Console.WriteLine(book1.RequestBook()); // "Sorry, this book is currently unavailable."
Console.WriteLine(book1.ReturnBook());  // "Book returned successfully..."