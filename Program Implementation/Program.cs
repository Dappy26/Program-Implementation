using System;
// Required for using the StringBuilder class
using System.Text;

namespace StringAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // --- Concatenate three strings ---

            // Declare three separate string variables
            string part1 = "Learning C# ";
            string part2 = "is incredibly fun ";
            string part3 = "and I gain a lot of very powerful knowledge!";

            // Concatenate the three strings using the + operator and store the result
            string combinedString = part1 + part2 + part3;

            // Print the concatenated result to the console
            Console.WriteLine("1. Concatenated String:");
            Console.WriteLine(combinedString);
            Console.WriteLine(); // Prints a blank line for spacing


            // --- Convert a string to uppercase ---

            string originalText = "hello, this text was originally lowercase.";

            // Use the ToUpper() method to convert the entire string to uppercase
            string uppercaseText = originalText.ToUpper();

            // Print the uppercase result to the console
            Console.WriteLine("2. Uppercase String:");
            Console.WriteLine(uppercaseText);
            Console.WriteLine();


            // --- Build a paragraph using StringBuilder ---

            // Instantiate a new StringBuilder object
            StringBuilder paragraph = new StringBuilder();

            // Append the first sentence to the StringBuilder object
            paragraph.Append("This is the first sentence of the paragraph. ");

            // Append the second sentence
            paragraph.Append("By using StringBuilder, we can efficiently build strings without creating multiple objects in memory. ");

            // Append the third and final sentence
            paragraph.Append("Finally, this sentence completes our dynamically built paragraph.");

            // Print the final built paragraph by converting the StringBuilder object to a standard string
            Console.WriteLine("3. StringBuilder Paragraph:");
            Console.WriteLine(paragraph.ToString());


            // Keeps the console window open until the user presses a key
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}