namespace NumeratorDenominatorProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Enter Numerator: ");
                int numerator = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Denominator: ");
                int denominator = Convert.ToInt32(Console.ReadLine());

                int result = numerator / denominator;

                Console.WriteLine("Result: " + result);
            }

            catch (FormatException)
            {
                Console.WriteLine("Invalid Input. Please enter a numeric value.");
            }

            catch (DivideByZeroException)
            {
                Console.WriteLine("Error. Cannot divide by zero.");
            }

            finally
            {
                Console.WriteLine();
                Console.WriteLine("****************");
                Console.WriteLine("Program complete");
                Console.WriteLine("****************");
            }
        }
    }
}
