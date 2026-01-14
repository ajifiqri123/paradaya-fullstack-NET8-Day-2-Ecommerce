using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EcommerceMVC.Models;
using EcommerceMVC.Services;

namespace EcommerceMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IProductServices _productServices;

    public HomeController(ILogger<HomeController> logger, IProductServices productServices)
    {
        _logger = logger;
        _productServices = productServices;
    }

    public IActionResult Index()
    {
        var products = _productServices.GetProducts();
        return View(products);
    }

    public IActionResult Details(int id)
    {
        var product = _productServices.GetProductById(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
