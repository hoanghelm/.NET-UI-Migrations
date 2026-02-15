using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Backoffice.Controllers;

[Area("Backoffice")]
[Authorize(Policy = PolicyNames.CanManageProducts)]
public class ProductManagementController : Controller
{
    private readonly ICacheManager _cacheManager;

    public ProductManagementController(ICacheManager cacheManager)
    {
        _cacheManager = cacheManager;
    }

    public IActionResult Index() => View();

    public IActionResult Create()
    {
        ViewBag.Categories = _cacheManager.GetCategories();
        return View();
    }

    public IActionResult Edit(Guid id)
    {
        ViewBag.ProductId = id;
        ViewBag.Categories = _cacheManager.GetCategories();
        return View();
    }
}
