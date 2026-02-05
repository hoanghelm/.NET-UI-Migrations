using eCommmerce.BusinessLogics.DTOs;
using eCommmerce.BusinessLogics.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Mvc.Controllers;

public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index()
    {
        var categoriesResult = await _productService.GetCategoriesAsync();
        ViewBag.Categories = categoriesResult.Data ?? Enumerable.Empty<string>();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] ProductFilterDto filter)
    {
        var result = await _productService.GetAllAsync(filter);

        if (!result.IsSuccess)
            return BadRequest(new { errors = result.Errors });

        return Json(new
        {
            data = result.Data!.Items,
            recordsTotal = result.Data.TotalCount,
            recordsFiltered = result.Data.TotalCount,
            pageNumber = result.Data.PageNumber,
            pageSize = result.Data.PageSize,
            totalPages = result.Data.TotalPages
        });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _productService.GetByIdAsync(id);

        if (!result.IsSuccess)
            return NotFound();

        return View(result.Data);
    }

    public async Task<IActionResult> Create()
    {
        var categoriesResult = await _productService.GetCategoriesAsync();
        ViewBag.Categories = categoriesResult.Data ?? Enumerable.Empty<string>();
        return View(new CreateProductDto { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var result = await _productService.CreateAsync(dto);

        if (!result.IsSuccess)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);

            var categoriesResult = await _productService.GetCategoriesAsync();
            ViewBag.Categories = categoriesResult.Data ?? Enumerable.Empty<string>();
            return View(dto);
        }

        TempData["SuccessMessage"] = "Product created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _productService.GetByIdAsync(id);

        if (!result.IsSuccess)
            return NotFound();

        var dto = new UpdateProductDto
        {
            Id = result.Data!.Id,
            Name = result.Data.Name,
            Description = result.Data.Description,
            SKU = result.Data.SKU,
            Price = result.Data.Price,
            StockQuantity = result.Data.StockQuantity,
            Category = result.Data.Category,
            IsActive = result.Data.IsActive
        };

        var categoriesResult = await _productService.GetCategoriesAsync();
        ViewBag.Categories = categoriesResult.Data ?? Enumerable.Empty<string>();
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateProductDto dto)
    {
        var result = await _productService.UpdateAsync(dto);

        if (!result.IsSuccess)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);

            var categoriesResult = await _productService.GetCategoriesAsync();
            ViewBag.Categories = categoriesResult.Data ?? Enumerable.Empty<string>();
            return View(dto);
        }

        TempData["SuccessMessage"] = "Product updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _productService.DeleteAsync(id);

        if (!result.IsSuccess)
            return Json(new { success = false, errors = result.Errors });

        return Json(new { success = true });
    }
}
