using Microsoft.EntityFrameworkCore;
using SessionDemo.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SessionDemo
{
    internal class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Cateogry> cateogries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server = localhost;Database = ReadMore Books;Trusted_Connection = true ; TrustServerCertificate = true ");
        }

         
    }
}
