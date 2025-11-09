using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Vasile_Patricia_Lab2.Data;
using Vasile_Patricia_Lab2.Models;

namespace Vasile_Patricia_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Vasile_Patricia_Lab2.Data.Vasile_Patricia_Lab2Context _context;

        public DetailsModel(Vasile_Patricia_Lab2.Data.Vasile_Patricia_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing = await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);
            if (borrowing == null)
            {
                return NotFound();
            }
            else
            {
                Borrowing = borrowing;
            }
            return Page();
        }
    }
}
