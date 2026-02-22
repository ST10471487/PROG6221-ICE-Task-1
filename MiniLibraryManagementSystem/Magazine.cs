using System;
using System.Collections.Generic;
using System.Text;

namespace MiniLibraryManagementSystem
{
    internal class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string PublicationFrequency { get; set; }

        public Magazine(string title, string author, int yearPublished, int issueNumber, string publicationFrequency)
            : base(title, author, yearPublished)
        {
            IssueNumber = issueNumber;
            PublicationFrequency = publicationFrequency;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("Issue Number: " + IssueNumber);
            Console.WriteLine("Publication Frequency: " + PublicationFrequency);
        }
    }
}
