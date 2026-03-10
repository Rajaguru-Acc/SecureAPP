using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SafeVault.Data;
using System.Threading.Tasks;

namespace SafeVault.Pages.Users
{
    public class CreateModel : PageModel
    {
        private readonly SafeVaultContext _context;

        [BindProperty]
        public User User { get; set; }

        public CreateModel(SafeVaultContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.Users.Add(User);
            await _context.SaveChangesAsync();
            return RedirectToPage("/Users/Index");
        }
    }
}
