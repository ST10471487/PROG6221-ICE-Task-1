using System;
using System.Collections.Generic;
using System.Text;

namespace MiniLibraryManagementSystem
{
    internal class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublished { get; set; }
        public bool IsAvailable { get; set; } = true;

        public LibraryItem(string title, string author, int yearPublished)
        {
            Title = title;
            Author = author;
            YearPublished = yearPublished;
        }

        public virtual void Display()
        {
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Author: " + Author);
            Console.WriteLine("Year Published: " + YearPublished);
            Console.WriteLine("Avaliable: " + IsAvailable);
        }

        // Bonus task
        public void Checkout()
        {
            if (!IsAvailable)
            {
                throw new InvalidOperationException("This item has already been checked out.");
            }

            IsAvailable = false;
            Console.WriteLine("Item has been checked out successfully.");
        }
    }
}
