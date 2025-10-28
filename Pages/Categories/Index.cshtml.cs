using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vasile_Patricia_Lab2.Data;
using Vasile_Patricia_Lab2.Models;

namespace Vasile_Patricia_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Vasile_Patricia_Lab2.Data.Vasile_Patricia_Lab2Context _context;

        public IndexModel(Vasile_Patricia_Lab2.Data.Vasile_Patricia_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Category = await _context.Category.ToListAsync();
        }
    }
}
