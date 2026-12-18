using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Services;
namespace WebLabsV06.Controllers;

public class ProductController : Controller
{
    public IActionResult Index(string genre)
    {
        ViewData["Genre"] = genre;
        var books = string.IsNullOrEmpty(genre)
            ? BookCatalog.All
            : BookCatalog.All.Where(b => b.Genre == genre).ToList();
        return View(books);
    }

    [Authorize]
    public IActionResult UserProducts()
    {
        var ids = CartStore.Orders.TryGetValue(User.Identity.Name, out var orders) ? orders : new List<int>();
        var books = ids.Select(BookCatalog.Find).Where(b => b != null).ToList();
        return View(books);
    }
}
