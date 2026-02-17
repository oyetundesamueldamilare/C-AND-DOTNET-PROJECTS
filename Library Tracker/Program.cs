using System;
using Library_Tracker;

        var book1 = new Book()
        {
            Title = "The Great Gatsby",
            Author = "F. Scott Fitzgerald",
            ISBN = "23468",
            IsBorrowed = true
        };

        var book2 = new Book()
        {
            Title = "To Kill a Mockingbird",
            Author = "Harper Lee",
            ISBN = "23469",
            IsBorrowed = false
        };

        var book3 = new Book()
        {
            Title = "1984",
            Author = "George Orwell",
            ISBN = "23470",
            IsBorrowed = true
        };

        book1.DisplayInfo();
        book2.DisplayInfo();
        book3.DisplayInfo();

        book1.Available();
        book2.Available();      
        book3.Available();