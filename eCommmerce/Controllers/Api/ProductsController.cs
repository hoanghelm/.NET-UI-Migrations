using eCommmerce.BusinessLogics.EF.DTOs.Products;
using eCommmerce.BusinessLogics.EF.Interfaces;
using eCommmerce.Common.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers.Api;

[Route("api/products")]
public class ProductsController : BaseApiController
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] ProductFilterDto filter)
        => ToResponse(await _productService.GetAllAsync(filter));

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id)
        => ToResponse(await _productService.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Policy = PolicyNames.CanManageProducts)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        => ToResponse(await _productService.CreateAsync(dto));

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PolicyNames.CanManageProducts)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto)
    {
        dto.Id = id;
        return ToResponse(await _productService.UpdateAsync(dto));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PolicyNames.CanManageProducts)]
    public async Task<IActionResult> Delete(Guid id)
        => ToResponse(await _productService.DeleteAsync(id));
}
