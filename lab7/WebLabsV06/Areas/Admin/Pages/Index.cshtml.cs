using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebLabsV06.DAL.Entities;
namespace WebLabsV06.Areas.Admin.Pages;

[Authorize(Roles = "admin")]
public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> _users;
    public IndexModel(UserManager<ApplicationUser> users) => _users = users;

    public List<string> Users { get; private set; } = new();

    public void OnGet() => Users = _users.Users.OrderBy(u => u.Email).Select(u => u.Email).ToList();
}
