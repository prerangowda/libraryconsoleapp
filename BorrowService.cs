using System;
using System.Collections.Generic;
using System.Linq;
using BookManagerApp.Models;

namespace BookManagerApp.Services
{
    public class BorrowService
    {
        private readonly List<Book> books;
        private readonly Dictionary<string, User> users;

        public BorrowService(List<Book> books, Dictionary<string, User> users)
        {
            this.books = books ?? new List<Book>();
            this.users = users ?? new Dictionary<string, User>();
        }

        public void BorrowBook(string username)
        {
            Console.Clear();
            Console.WriteLine("=== Borrow a Book ===");

            if (!users.ContainsKey(username))
            {
                users[username] = new User(username);
            }

            var user = users[username];

            if (!books.Any())
            {
                Console.WriteLine("⚠️ No books available to borrow.");
                return;
            }

            Console.WriteLine("\nAvailable Books:");
            foreach (var book in books)
            {
                Console.WriteLine($"{book.Id}: {book.Title} by {book.Author}");
            }

            Console.Write("Enter Book ID to borrow: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("❌ Invalid ID!");
                return;
            }

            var selectedBook = books.FirstOrDefault(b => b.Id == id);

            if (selectedBook == null)
            {
                Console.WriteLine("❌ Book not found!");
                return;
            }

            if (user.BorrowedBooks.Any(b => b.Id == id))
            {
                Console.WriteLine("⚠️ You already borrowed this book.");
                return;
            }

            user.BorrowedBooks.Add(selectedBook);
            Console.WriteLine($"✅ {username} borrowed \"{selectedBook.Title}\" successfully!");
        }

        public void ViewBorrowed(string username)
        {
            if (!users.ContainsKey(username))
            {
                Console.WriteLine("⚠️ User not found.");
                return;
            }

            var user = users[username];

            Console.WriteLine($"\n📚 {username}'s Borrowed Books:");
            if (!user.BorrowedBooks.Any())
            {
                Console.WriteLine("⚠️ No books borrowed.");
                return;
            }

            foreach (var book in user.BorrowedBooks)
            {
                Console.WriteLine($"{book.Id}: {book.Title} by {book.Author}");
            }
        }
    }
}