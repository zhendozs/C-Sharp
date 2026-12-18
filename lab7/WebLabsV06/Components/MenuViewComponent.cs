using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Models;
namespace WebLabsV06.Components;

public class MenuViewComponent : ViewComponent
{
    private readonly List<MenuItem> _menuItems = new()
    {
        new MenuItem { Controller = "Home", Action = "Index", Text = "Главная" },
        new MenuItem { Controller = "Product", Action = "Index", Text = "Каталог" },
        new MenuItem { IsPage = true, Area = "Admin", Page = "/Index", Text = "Администрирование" },
        new MenuItem { Controller = "Lab", Action = "Index", Text = "Лабы 1–2" }
    };

    public IViewComponentResult Invoke()
    {
        var controller = ViewContext.RouteData.Values["controller"];
        var area = ViewContext.RouteData.Values["area"];

        foreach (var item in _menuItems)
        {
            var matchController = controller?.Equals(item.Controller) ?? false;
            var matchArea = area?.Equals(item.Area) ?? false;
            if (matchController || matchArea) item.Active = "active";
        }
        return View(_menuItems);
    }
}
