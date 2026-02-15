using eCommmerce.BusinessLogics.EF.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace eCommmerce.Areas.Storefront.Controllers;

[Area("Storefront")]
[Authorize]
public class CartController : Controller
{
    public IActionResult Index() => View();
    public IActionResult Checkout() => View();
}
