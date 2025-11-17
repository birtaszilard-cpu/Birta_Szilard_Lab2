using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Birta_Szilard_Lab2.Models;

namespace Birta_Szilard_Lab2.Data
{
    public class Birta_Szilard_Lab2Context : DbContext
    {
        public Birta_Szilard_Lab2Context (DbContextOptions<Birta_Szilard_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Birta_Szilard_Lab2.Models.Book> Book { get; set; } = default!;
    }
}
