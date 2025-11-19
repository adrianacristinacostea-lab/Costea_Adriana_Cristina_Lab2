using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Costea_Adriana_Cristina_Lab2.Models;

namespace Costea_Adriana_Cristina_Lab2.Data
{
    public class Costea_Adriana_Cristina_Lab2Context : DbContext
    {
        public Costea_Adriana_Cristina_Lab2Context (DbContextOptions<Costea_Adriana_Cristina_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Costea_Adriana_Cristina_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Costea_Adriana_Cristina_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Costea_Adriana_Cristina_Lab2.Models.Author> Author { get; set; } = default!;

        public DbSet<Costea_Adriana_Cristina_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Costea_Adriana_Cristina_Lab2.Models.BookCategory> BookCategory { get; set; } = default!;
        public DbSet<Costea_Adriana_Cristina_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Costea_Adriana_Cristina_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
