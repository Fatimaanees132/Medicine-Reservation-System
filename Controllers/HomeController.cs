using Microsoft.AspNetCore.Mvc;
namespace MediReserve.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => View();
}
