using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using BookManagerApp.Models;

namespace BookManagerApp.Services
{
    public static class StorageService
    {
        // ✅ Change this to your desired folder path
        public static readonly string basePath = @"C:\visual studio projects";

        public static readonly string booksFile = Path.Combine(basePath, ".json");
        public static readonly string usersFile = Path.Combine(basePath, ".json");

        // Save data
        public static void Save(List<Book> books, Dictionary<string, User> users)
        {
            try
            {
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }

                File.WriteAllText(booksFile, JsonSerializer.Serialize(books, new JsonSerializerOptions { WriteIndented = true }));
                File.WriteAllText(usersFile, JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving data: {ex.Message}");
            }
        }

        // Load data
        public static (List<Book>, Dictionary<string, User>) Load()
        {
            List<Book> books = new List<Book>();
            Dictionary<string, User> users = new Dictionary<string, User>();

            try
            {
                if (File.Exists(booksFile))
                {
                    string booksJson = File.ReadAllText(booksFile);
                    books = JsonSerializer.Deserialize<List<Book>>(booksJson) ?? new List<Book>();
                }

                if (File.Exists(usersFile))
                {
                    string usersJson = File.ReadAllText(usersFile);
                    users = JsonSerializer.Deserialize<Dictionary<string, User>>(usersJson) ?? new Dictionary<string, User>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error loading data: {ex.Message}");
            }

            return (books, users);
        }
    }
}
