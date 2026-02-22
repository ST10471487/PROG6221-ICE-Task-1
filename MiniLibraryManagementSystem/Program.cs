namespace MiniLibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("Iron Lung", "Mark Fishback", 2026, "123456789", 900);
            Magazine magazine = new Magazine("Tech Today", "Hopium Copium", 2022, 15, "Monthly");

            book.Display();
            Console.WriteLine();

            magazine.Display();
            Console.WriteLine();

            // Testing the bonus method
            try
            {
                book.Checkout(); // Student borrows book
                book.Checkout(); // Another student tries to borrow the book and throws exception
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
