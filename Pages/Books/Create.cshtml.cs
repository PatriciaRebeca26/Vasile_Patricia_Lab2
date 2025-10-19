using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Vasile_Patricia_Lab2.Data;
using Vasile_Patricia_Lab2.Models;

namespace Vasile_Patricia_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Vasile_Patricia_Lab2.Data.Vasile_Patricia_Lab2Context _context;

        public CreateModel(Vasile_Patricia_Lab2.Data.Vasile_Patricia_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "Id", "PublisherName");
            ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "LastName");

            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["PublisherID"] = new SelectList(_context.Set<Publisher>(), "Id", "PublisherName", Book?.PublisherID);
                ViewData["AuthorID"] = new SelectList(_context.Set<Author>(), "ID", "LastName", Book?.AuthorID);


                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
