using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace WebLabsV06.Areas.Admin.Pages;

[Authorize(Roles = "admin")]
public class IndexModel : PageModel
{
    public void OnGet() { }
}
