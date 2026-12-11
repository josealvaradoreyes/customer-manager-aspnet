using System.Diagnostics;
using CustomerManager.Models;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManager.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Exportar() => View();

    public IActionResult VisorXml() => View();

    public IActionResult VisorJson() => View();

    public IActionResult Calculadora() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
