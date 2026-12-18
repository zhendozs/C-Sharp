using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Models;
using WebLabsV06.Services;
namespace WebLabsV06.Controllers;

public class CartController : Controller
{
    public IActionResult Index()
    {
        var lines = CartStore.Get(HttpContext.Session)
            .GroupBy(id => id)
            .Select(g => new CartLine(BookCatalog.Find(g.Key), g.Count()))
            .Where(l => l.Book != null)
            .ToList();
        return View(lines);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(int id, string returnUrl)
    {
        if (BookCatalog.Find(id) != null)
        {
            var ids = CartStore.Get(HttpContext.Session);
            ids.Add(id);
            CartStore.Save(HttpContext.Session, ids);
        }
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl : "/");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var ids = CartStore.Get(HttpContext.Session);
        ids.Remove(id);
        CartStore.Save(HttpContext.Session, ids);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize]
    public IActionResult Checkout()
    {
        var ids = CartStore.Get(HttpContext.Session);
        if (ids.Count == 0) return RedirectToAction(nameof(Index));
        CartStore.Orders.AddOrUpdate(User.Identity.Name, ids, (_, old) => old.Concat(ids).ToList());
        CartStore.Save(HttpContext.Session, new List<int>());
        return RedirectToAction("UserProducts", "Product");
    }
}
