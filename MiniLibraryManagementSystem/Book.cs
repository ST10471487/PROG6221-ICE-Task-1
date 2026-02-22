using System;
using System.Collections.Generic;
using System.Text;

namespace MiniLibraryManagementSystem
{
    internal class Book : LibraryItem
    {
        public string ISBN { get; set; }
        public int NumberOfPages { get; set; }

        public Book(string title, string author, int yearPublished, string isbn, int numberOfPages)
            : base(title, author, yearPublished)
        {
            ISBN = isbn;
            NumberOfPages = numberOfPages;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("ISBN: " + ISBN);
            Console.WriteLine("Number of Pages: " + NumberOfPages);
        }
    }
}
