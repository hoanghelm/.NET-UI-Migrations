using eCommmerce.BusinessLogics.EF.DTOs.Cart;
using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Controllers.Api;

[Route("api/cart")]
[Authorize]
public class CartController : BaseApiController
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
        => ToResponse(await _cartService.GetCartAsync(CurrentUserId));

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddToCartDto dto)
        => ToResponse(await _cartService.AddItemAsync(CurrentUserId, dto));

    [HttpPut("items")]
    public async Task<IActionResult> UpdateItem([FromBody] UpdateCartItemDto dto)
        => ToResponse(await _cartService.UpdateItemAsync(CurrentUserId, dto));

    [HttpDelete("items/{cartItemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid cartItemId)
        => ToResponse(await _cartService.RemoveItemAsync(CurrentUserId, cartItemId));

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
        => ToResponse(await _cartService.ClearCartAsync(CurrentUserId));
}
