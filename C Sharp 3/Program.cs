using System;
using System.Collections.Generic;

namespace C_Sharp_3
{
    class Program
    {
        static void Main()
        {
            Book b1 = new Book("001", "C# Basics", new string[] { "Ali", "Mona" }, new DateTime(2023, 1, 10), 250);
            Book b2 = new Book("002", "ASP.NET Core Guide", new string[] { "Tamer", "Youssef" }, new DateTime(2024, 5, 15), 320.50m);
            Book b3 = new Book("003", "SQL Fundamentals", new string[] { "Sara" }, new DateTime(2022, 11, 20), 180);

            List<Book> myBooks = new List<Book> { b1, b2, b3 };

            Console.WriteLine("=== Book Titles ===");
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetTitle);

            Console.WriteLine("\n=== Book Prices ===");
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetPrice);

            Console.WriteLine("\n=== Book Authors ===");
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetAuthor);
            /////////////////////////////////////////////////////////////////////////////////////
            Func<Book, string> fPtr = BookFunctions.GetPrice;
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetPrice);
            Func<Book, string> Auth = BookFunctions.GetAuthor;
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetAuthor);
            Func<Book, string> titl = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetTitle);
            ////////////////////////////////////////////////////////////////////////////////////
            GetBook fPtrAnon = delegate (Book B)
            {
                return B.ISBN;
            };
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetTitle);

            GetBook fFPtrAnon = delegate (Book B)
            {
                return B.ISBN;
            };
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetPrice);
            GetBook fptrAnon = delegate (Book B)
            {
                return B.ISBN;
            };
            ////////////////////////////////////////////////////////////////////////////////////
            LibraryEngine.ProcessBooks(myBooks, BookFunctions.GetAuthor);
            GetBook fPtrLambda = (B) => B.PublicationDate.ToShortDateString();
            LibraryEngine.ProcessBooks(myBooks, fPtrLambda);


        }
    }
}
