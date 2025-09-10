using System;
using System.Collections.Generic;

namespace BookManagerApp.Models
{
    [Serializable]
    public class User
    {
        public string Name { get; set; }
        public List<Book> BorrowedBooks { get; set; }

        public User() { }
        public User(string name)
        {
            

            Name = name;
            BorrowedBooks = new List<Book>();
        }
    }
}
