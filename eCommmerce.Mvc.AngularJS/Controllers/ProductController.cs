using eCommmerce.BusinessLogics.DTOs;
using eCommmerce.BusinessLogics.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Mvc.AngularJS.Controllers;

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
            return BadRequest(new { success = false, errors = result.Errors });

        return Json(new
        {
            success = true,
            data = result.Data!.Items,
            totalCount = result.Data.TotalCount,
            pageNumber = result.Data.PageNumber,
            pageSize = result.Data.PageSize,
            totalPages = result.Data.TotalPages
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var result = await _productService.GetCategoriesAsync();
        return Json(new { success = true, data = result.Data ?? Enumerable.Empty<string>() });
    }

    [HttpGet]
    public async Task<IActionResult> GetProduct(Guid id)
    {
        var result = await _productService.GetByIdAsync(id);

        if (!result.IsSuccess)
            return NotFound(new { success = false, errors = result.Errors });

        return Json(new { success = true, data = result.Data });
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
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var result = await _productService.CreateAsync(dto);

        if (!result.IsSuccess)
            return BadRequest(new { success = false, errors = result.Errors });

        return Json(new { success = true, data = result.Data });
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var result = await _productService.GetByIdAsync(id);

        if (!result.IsSuccess)
            return NotFound();

        var categoriesResult = await _productService.GetCategoriesAsync();
        ViewBag.Categories = categoriesResult.Data ?? Enumerable.Empty<string>();
        return View(result.Data);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateProductDto dto)
    {
        var result = await _productService.UpdateAsync(dto);

        if (!result.IsSuccess)
            return BadRequest(new { success = false, errors = result.Errors });

        return Json(new { success = true });
    }

    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _productService.DeleteAsync(id);

        if (!result.IsSuccess)
            return BadRequest(new { success = false, errors = result.Errors });

        return Json(new { success = true });
    }
}
