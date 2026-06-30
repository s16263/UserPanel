using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UserPanel.Models;

namespace UserPanel.Controllers;

public class HomeController : Controller
{
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
