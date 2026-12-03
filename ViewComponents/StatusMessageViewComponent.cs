using Microsoft.AspNetCore.Mvc;

namespace MediReserve.ViewComponents;

public class StatusMessageViewComponent : ViewComponent
{
    public IViewComponentResult Invoke(string? message) => View("Default", message);
}
