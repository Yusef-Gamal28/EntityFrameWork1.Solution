using System;
using System.Collections.Generic;
using System.Text;

namespace SessionDemo.Models
{
    internal class Book
    {
        public int id { get; set; }

        public string? Title { get; set; }

        public string ISBN { get; set; }

        public Decimal Price { get; set; }  

        public int NumberOfPages { get; set; }

        public int PublishYear { get; set; }

        public bool InStock { get; set; }
    }
}
