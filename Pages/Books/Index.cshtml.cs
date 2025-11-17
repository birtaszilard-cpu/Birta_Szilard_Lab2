using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Birta_Szilard_Lab2.Data;
using Birta_Szilard_Lab2.Models;

namespace Birta_Szilard_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Birta_Szilard_Lab2.Data.Birta_Szilard_Lab2Context _context;

        public IndexModel(Birta_Szilard_Lab2.Data.Birta_Szilard_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book.ToListAsync();
        }
    }
}
