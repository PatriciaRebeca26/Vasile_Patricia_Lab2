using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vasile_Patricia_Lab2.Models;

namespace Vasile_Patricia_Lab2.Data
{
    public class Vasile_Patricia_Lab2Context : DbContext
    {
        public Vasile_Patricia_Lab2Context (DbContextOptions<Vasile_Patricia_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Book> Book { get; set; } = default!;
        public DbSet<Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Category> Category { get; set; } = default!;
        public DbSet<Member> Member { get; set; } = default!;
        public DbSet<Borrowing> Borrowing { get; set; } = default!;
    }
}

