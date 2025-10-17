using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextAnalis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Text Analyzer ===");
            Console.WriteLine("Enter your text (finish with an empty line):");

            string input = "";
            string line;

           
            while (true)
            {
                line = Console.ReadLine();
                if (string.IsNullOrEmpty(line)) break;
                input += line + "\n";
            }

      
            int totalChars = input.Length;                        
            int visibleChars = input.Replace(" ", "").Replace("\n", "").Length; 
            int spaces = input.Split(' ').Length - 1;               
            int lines = input.Split('\n').Length - 1;              
            int words = input.Split(new char[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;

            
            Console.WriteLine("\n=== Analysis Result ===");
            Console.WriteLine($"Words: {words}");
            Console.WriteLine($"Spaces: {spaces}");
            Console.WriteLine($"Total characters (with spaces/newlines): {totalChars}");
            Console.WriteLine($"Visible characters (excluding spaces/newlines): {visibleChars}");
            Console.WriteLine($"Lines: {lines}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}