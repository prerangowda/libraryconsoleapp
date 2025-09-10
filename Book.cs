using System;

namespace BookManagerApp.Models
{
    [Serializable]
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Title} by {Author} (ISBN: {ISBN})";
        }
    }
}
