using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace WebLabsV06.Controllers;

public class ProductController : Controller
{
    public IActionResult Index() => View();

    [Authorize]
    public IActionResult UserProducts() => View();
}
