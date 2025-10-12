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
    public class DetailsModel : PageModel
    {
        private readonly JINGA_DIANA_LAB2.Data.JINGA_DIANA_LAB2Context _context;

        public DetailsModel(JINGA_DIANA_LAB2.Data.JINGA_DIANA_LAB2Context context)
        {
            _context = context;
        }

        public Author Authors { get; set; } = default!;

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
                Authors = authors;
            }
            return Page();
        }
    }
}
