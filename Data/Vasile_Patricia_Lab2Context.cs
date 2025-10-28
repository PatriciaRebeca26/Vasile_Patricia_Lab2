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

        public DbSet<Vasile_Patricia_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Vasile_Patricia_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Vasile_Patricia_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Vasile_Patricia_Lab2.Models.Category> Category { get; set; } = default!;
    }
}
