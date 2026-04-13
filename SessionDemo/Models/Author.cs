using System;
using System.Collections.Generic;
using System.Text;

namespace SessionDemo.Models
{
    internal class Author
    {
        public int id { get; set; }

        public string FirstName { get; set; }   

        public string? LastName { get; set; }

        public string Email { get; set; }   

        public string? ShortBiography { get; set; }
        public DateTime DateOfBirth { get; set; }
    }
}
