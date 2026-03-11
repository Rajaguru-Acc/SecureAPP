using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SafeVault.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly SafeVaultContext _context;
        public IList<User> Users { get; set; }

        public IndexModel(SafeVaultContext context)
        {
            _context = context;
        }

        public async Task OnGetAsync()
        {
            Users = await _context.Users.AsNoTracking().ToListAsync();
        }
    }
}
