using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using System.Threading.Tasks;

namespace SafeVault.Pages.Users
{
    public class SearchModel : PageModel
    {
        private readonly SafeVaultContext _context;

        public User User { get; set; }

        [BindProperty]
        public string Username { get; set; }

        public SearchModel(SafeVaultContext context)
        {
            _context = context;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                ModelState.AddModelError("Username", "Username is required.");
                return Page();
            }

            // Secure parameterized query
            User = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == Username);

            if (User == null)
            {
                ModelState.AddModelError("Username", "User not found.");
            }
            return Page();
        }
    }
}
