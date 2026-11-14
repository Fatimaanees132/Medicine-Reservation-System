using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace MediReserve.Controllers;
[Authorize(Roles = "Customer")]
public class CustomerController : Controller
{
    public IActionResult Index() => View();
}
