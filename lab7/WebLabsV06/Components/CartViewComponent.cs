using Microsoft.AspNetCore.Mvc;
namespace WebLabsV06.Components;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke() => View();
}
