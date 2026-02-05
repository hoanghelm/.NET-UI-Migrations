using eCommmerce.BusinessLogics.DTOs;
using eCommmerce.BusinessLogics.Interfaces;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Mvc.Teleriks.Controllers;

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

    [HttpPost]
    public async Task<IActionResult> GetProducts([DataSourceRequest] DataSourceRequest request)
    {
        try
        {
            var filter = new ProductFilterDto
            {
                PageNumber = 1,
                PageSize = 1000
            };

            var result = await _productService.GetAllAsync(filter);

            if (!result.IsSuccess)
            {
                return Json(new DataSourceResult { Errors = string.Join(", ", result.Errors) });
            }

            var products = result.Data!.Items.ToList();
            return Json(products.ToDataSourceResult(request));
        }
        catch (Exception ex)
        {
            return Json(new DataSourceResult { Errors = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([DataSourceRequest] DataSourceRequest request, ProductDto model)
    {
        try
        {
            if (model == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid product data");
                return Json(new[] { model }.ToDataSourceResult(request, ModelState));
            }

            var dto = new CreateProductDto
            {
                Name = model.Name,
                Description = model.Description,
                SKU = model.SKU,
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                Category = model.Category,
                IsActive = model.IsActive
            };

            var result = await _productService.CreateAsync(dto);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return Json(new[] { model }.ToDataSourceResult(request, ModelState));
            }

            return Json(new[] { result.Data }.ToDataSourceResult(request, ModelState));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }
    }

    [HttpPost]
    public async Task<IActionResult> UpdateProduct([DataSourceRequest] DataSourceRequest request, ProductDto model)
    {
        try
        {
            if (model == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid product data");
                return Json(new[] { model }.ToDataSourceResult(request, ModelState));
            }

            var dto = new UpdateProductDto
            {
                Id = model.Id,
                Name = model.Name,
                Description = model.Description,
                SKU = model.SKU,
                Price = model.Price,
                StockQuantity = model.StockQuantity,
                Category = model.Category,
                IsActive = model.IsActive
            };

            var result = await _productService.UpdateAsync(dto);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return Json(new[] { model }.ToDataSourceResult(request, ModelState));
            }

            return Json(new[] { result.Data }.ToDataSourceResult(request, ModelState));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteProduct([DataSourceRequest] DataSourceRequest request, ProductDto model)
    {
        try
        {
            if (model == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid product data");
                return Json(new[] { model }.ToDataSourceResult(request, ModelState));
            }

            var result = await _productService.DeleteAsync(model.Id);

            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);
            }

            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return Json(new[] { model }.ToDataSourceResult(request, ModelState));
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var result = await _productService.GetCategoriesAsync();
        var categories = result.Data?.Select(c => new { Text = c, Value = c }) ?? Enumerable.Empty<object>();
        return Json(categories);
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var result = await _productService.GetByIdAsync(id);

        if (!result.IsSuccess)
            return NotFound();

        return View(result.Data);
    }
}
