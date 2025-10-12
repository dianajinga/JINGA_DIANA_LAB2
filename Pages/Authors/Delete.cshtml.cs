using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using JINGA_DIANA_LAB2.Data;
using JINGA_DIANA_LAB2.Models;

namespace JINGA_DIANA_LAB2.Pages.Authors
{
    public class DeleteModel : PageModel
    {
        private readonly JINGA_DIANA_LAB2.Data.JINGA_DIANA_LAB2Context _context;

        public DeleteModel(JINGA_DIANA_LAB2.Data.JINGA_DIANA_LAB2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Author Author { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authors = await _context.Author.FirstOrDefaultAsync(m => m.ID == id);

            if (authors == null)
            {
                return NotFound();
            }
            else
            {
                Author = authors;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var authors = await _context.Author.FindAsync(id);
            if (authors != null)
            {
                Author = authors;
                _context.Author.Remove(Author);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
