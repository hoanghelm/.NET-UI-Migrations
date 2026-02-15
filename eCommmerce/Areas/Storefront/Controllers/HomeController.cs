using eCommmerce.BusinessLogics.EF.DTOs.Products;
using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Storefront.Controllers;

[Area("Storefront")]
[AllowAnonymous]
public class HomeController : Controller
{
    private readonly ICacheManager _cacheManager;
    private readonly IProductService _productService;

    public HomeController(ICacheManager cacheManager, IProductService productService)
    {
        _cacheManager = cacheManager;
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = _cacheManager.GetCategories();
        var products = await _productService.GetAllAsync(new ProductFilterDto { PageSize = 8, IsActive = true });
        if (products.IsSuccess) ViewBag.FeaturedProducts = products.Data?.Items;
        return View();
    }
}
