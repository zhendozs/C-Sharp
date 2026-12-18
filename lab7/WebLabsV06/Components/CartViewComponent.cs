using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Models;
using WebLabsV06.Services;
namespace WebLabsV06.Components;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var ids = CartStore.Get(HttpContext.Session);
        var total = ids.Select(BookCatalog.Find).Where(b => b != null).Sum(b => b.Price);
        return View(new CartInfo(total, ids.Count));
    }
}
