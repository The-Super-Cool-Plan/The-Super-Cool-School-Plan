using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TSCSP.Core.Models.Classroom;
using TSCSP.Core.Data;

namespace TSCSP.Core.Pages.ClassroomPages;

public class CreateModel : PageModel
{
    private readonly TSCSPCoreContext _context;

    public CreateModel(TSCSPCoreContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Classroom Classroom { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Classrooms.Add(Classroom);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
