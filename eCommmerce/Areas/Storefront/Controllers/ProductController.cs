using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Storefront.Controllers;

[Area("Storefront")]
[AllowAnonymous]
public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly ICacheManager _cacheManager;

    public ProductController(IProductService productService, ICacheManager cacheManager)
    {
        _productService = productService;
        _cacheManager = cacheManager;
    }

    public IActionResult Index()
    {
        ViewBag.Categories = _cacheManager.GetCategories();
        return View();
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _productService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();
        return View(result.Data);
    }
}
