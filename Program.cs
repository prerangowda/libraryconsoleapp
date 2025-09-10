using System;
using System.Collections.Generic;
using BookManagerApp.Models;
using BookManagerApp.Services;

class Program
{
    static void Main()
    {
        // Load books as List<Book> instead of Dictionary
        var (books, users) = StorageService.Load();

        var bookService = new BookService(books); // books is List<Book>
        var borrowService = new BorrowService(books, users);

        Console.WriteLine("Login as: \n1. Admin \n2. User");
        string choice = Console.ReadLine();

        if (choice == "1" && AuthService.LoginAsAdmin())
        {
            AdminMenu(bookService, borrowService, books, users);
        }
        else if (choice == "2")
        {
            Console.Write("Enter your username: ");
            string username = Console.ReadLine();
            UserMenu(bookService, borrowService, username);
        }
        else
        {
            Console.WriteLine("❌ Invalid login!");
        }

        StorageService.Save(books, users);
    }

    static void AdminMenu(BookService bookService, BorrowService borrowService,
                          List<Book> books, Dictionary<string, User> users)
    {
        while (true)
        {
            Console.WriteLine("\n--- Admin Menu ---");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Delete Book");
            Console.WriteLine("3. View Books");
            Console.WriteLine("4. Borrow Book");
            Console.WriteLine("5. Exit");
            string option = Console.ReadLine();

            switch (option)
            {
                case "1": bookService.AddBook(); break;
                case "2": bookService.DeleteBook(); break;
                case "3": bookService.ViewBooks(); break;
                case "4":
                    Console.Write("Enter user name: ");
                    borrowService.BorrowBook(Console.ReadLine());
                    break;
                case "5": return;
                default: Console.WriteLine("❌ Invalid option!"); break;
            }
        }
    }

    static void UserMenu(BookService bookService, BorrowService borrowService, string username)
    {
        while (true)
        {
            Console.WriteLine("\n--- User Menu ---");
            Console.WriteLine("1. View Books");
            Console.WriteLine("2. Borrow Book");
            Console.WriteLine("3. View My Borrowed Books");
            Console.WriteLine("4. Exit");
            string option = Console.ReadLine();

            switch (option)
            {
                case "1": bookService.ViewBooks(); break;
                case "2": borrowService.BorrowBook(username); break;
                case "3": borrowService.ViewBorrowed(username); break;
                case "4": return;
                default: Console.WriteLine("❌ Invalid option!"); break;
            }
        }
    }
}