using System;
using System.Collections.Generic;
using System.Linq;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public string GetDescription()
    {
        return $"Title: {Title}, Author: {Author}, Year: {Year}";
    }
}

class Program
{
    static void Main()
    {
        List<Book> library = new List<Book>
        {
            new Book("The Hobbit", "J.R.R. Tolkien", 1937),
            new Book("1984", "George Orwell", 1949),
            new Book("To Kill a Mockingbird", "Harper Lee", 1960),
            new Book("Brave New World", "Aldous Huxley", 1932),
            new Book("The Great Gatsby", "F. Scott Fitzgerald", 1925)
        };

        Console.WriteLine("=== Library ===");
        Console.WriteLine($"Total books in library: {library.Count}\n");

        foreach (var book in library)
        {
            Console.WriteLine(book.GetDescription());
        }

        Console.WriteLine("\nSearch by (title/author/year): ");
        string criteria = (Console.ReadLine() ?? "").Trim().ToLower();

        Console.WriteLine("Enter search value: ");
        string value = Console.ReadLine() ?? "";

        List<Book> results = new List<Book>();

        switch (criteria)
        {
            case "title":
                results = library
                    .Where(b => b.Title.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
                break;

            case "author":
                results = library
                    .Where(b => b.Author.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
                break;

            case "year":
                if (int.TryParse(value, out int year))
                {
                    results = library.Where(b => b.Year == year).ToList();
                }
                else
                {
                    Console.WriteLine("Invalid year format!");
                }
                break;

            default:
                Console.WriteLine("Unknown search criteria!");
                break;
        }

        Console.WriteLine("\n=== Search Results ===");
        if (results.Count > 0)
        {
            foreach (var book in results)
            {
                Console.WriteLine(book.GetDescription());
            }
        }
        else
        {
            Console.WriteLine("No books found.");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
