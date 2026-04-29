using System;

namespace MyWebsite2.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        // virtual path like ~/Media/Images/book1.jpg
        public string ImagePath { get; set; }
    }
}
