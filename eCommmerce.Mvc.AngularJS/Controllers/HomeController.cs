using eCommmerce.BusinessLogics.DTOs;
using eCommmerce.BusinessLogics.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Mvc.AngularJS.Controllers;

public class HomeController : Controller
{
    private readonly IProductService _productService;

    public HomeController(IProductService productService)
    {
        _productService = productService;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboardStats()
    {
        var filter = new ProductFilterDto { PageNumber = 1, PageSize = 1000 };
        var result = await _productService.GetAllAsync(filter);

        if (!result.IsSuccess || result.Data == null)
        {
            return Json(new { success = false });
        }

        var products = result.Data.Items.ToList();

        return Json(new
        {
            success = true,
            totalProducts = products.Count,
            activeProducts = products.Count(p => p.IsActive),
            lowStockProducts = products.Count(p => p.StockQuantity < 50),
            categories = products.Where(p => !string.IsNullOrEmpty(p.Category))
                                 .Select(p => p.Category)
                                 .Distinct()
                                 .Count()
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
