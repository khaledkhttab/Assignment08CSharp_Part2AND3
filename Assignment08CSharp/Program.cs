using Assignment08CSharp;
using System;
using System.Collections.Generic;

namespace Assignment08CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>()
            {
                new Book("111","C# Programming",
                new[]{"Ahmed","Ali"},
                new DateTime(2020,1,1),500),

                new Book("222","Java Programming",
                new[]{"Omar"},
                new DateTime(2021,5,10),600)
            };

            Console.WriteLine("------ Get Title ------");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetTitle);

            Console.WriteLine("------ Get Authors ------");
            LibraryEngine.ProcessBooks(books, BookFunctions.GetAuthors);

            Console.WriteLine("------ Anonymous Method (GetISBN) ------");
            LibraryEngine.ProcessBooks(books, delegate (Book B)
            {
                return B.ISBN;
            });

            Console.WriteLine("------ Lambda Expression (Publication Date) ------");
            LibraryEngine.ProcessBooks(books,
                B => B.PublicationDate.ToShortDateString());
        }
    }
}