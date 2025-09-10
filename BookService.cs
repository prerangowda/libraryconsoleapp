using System;
using System.Collections.Generic;
using System.Linq;
using BookManagerApp.Models;

namespace BookManagerApp.Services
{
    public class BookService
    {
        private List<Book> books;

        public BookService(List<Book> books)
        {
            this.books = books ?? new List<Book>();
        }

        public void AddBook()
        {
            try
            {
                Console.Clear();
                Console.WriteLine("=== Add a New Book ===");

                Console.Write("Enter Book ID: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine(" Invalid ID!");
                    return;
                }

                // Check duplicate by Id, ISBN, Title, Author
                if (books.Any(b => b.Id == id ||
                                   b.ISBN.Equals(Console.ReadLine(), StringComparison.OrdinalIgnoreCase) ||
                                   b.Title.Equals(Console.ReadLine(), StringComparison.OrdinalIgnoreCase) &&
                                   b.Author.Equals(Console.ReadLine(), StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine(" This book already exists!");
                    return;
                }

                Console.Write("Enter Title: ");
                string title = Console.ReadLine();

                Console.Write("Enter Author: ");
                string author = Console.ReadLine();

                Console.Write("Enter ISBN: ");
                string isbn = Console.ReadLine();

                // ✅ Create Book object
                Book newBook = new Book
                {
                    Id = id,
                    Title = title,
                    Author = author,
                    ISBN = isbn
                };

                books.Add(newBook);

                Console.WriteLine("Book added successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding book: {ex.Message}");
            }
        }

        public void DeleteBook()
        {
            Console.Write("Enter Book ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var bookToRemove = books.FirstOrDefault(b => b.Id == id);
                if (bookToRemove != null)
                {
                    books.Remove(bookToRemove);
                    Console.WriteLine("Book deleted!");
                }
                else
                {
                    Console.WriteLine(" Book not found!");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID!");
            }
        }

        public void ViewBooks()
        {
            Console.WriteLine("\n Available Books:");
            if (!books.Any())
            {
                Console.WriteLine(" No books available.");
                return;
            }

            foreach (var book in books)
                Console.WriteLine(book);
        }
    }
}
