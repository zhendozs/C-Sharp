using Microsoft.AspNetCore.Mvc;
using WebLabsV06.Services;
namespace WebLabsV06.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View(BookCatalog.All.Take(3).ToList());
}
