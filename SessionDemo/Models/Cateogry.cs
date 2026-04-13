using System;
using System.Collections.Generic;
using System.Text;

namespace SessionDemo.Models
{
    internal class Cateogry
    {
        public int id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
