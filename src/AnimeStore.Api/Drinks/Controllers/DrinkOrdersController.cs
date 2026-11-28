using System.Security.Cryptography;
using AnimeStore.Api.Drinks.Contracts;
using Koi.Web.Models;
using Koi.Web.Services;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;

namespace AnimeStore.Api.Drinks.Controllers;

[ApiController]
[Route("api/drinks")]
[TypeFilter(typeof(DrinkExceptionFilter))]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class DrinkOrdersController(OrderService orders, IDataProtectionProvider protection) : ControllerBase
{
    private const string CustomerPurpose = "Koi.OrderCustomer";
    private const string ReceiptPurpose = "Koi.OrderReceipt";

    [HttpGet("menu")]
    public async Task<DrinkMenuResponse> GetMenu(
        Guid? categoryId, Guid? drinkId, string? search, int page = 1)
    {
        var menu = await orders.GetPageAsync(categoryId, drinkId, page, search);

        return new DrinkMenuResponse(
            menu.Drinks.Select(drink => new DrinkOption(
                drink.Id, drink.Name,
                string.IsNullOrWhiteSpace(drink.Image) ? drink.Category.Image : drink.Image,
                drink.Description, drink.Category.Name, drink.Price)).ToList(),
            menu.Categories.Select(category => new DrinkCategoryOption(category.Id, category.Name)).ToList(),
            menu.Stores.Select(store => new DrinkStoreOption(store.Id, store.Name, store.Address, store.Hours)).ToList(),
            menu.Page,
            menu.DrinkCount,
            menu.HasMoreDrinks);
    }

    [HttpGet("token")]
    public DrinkCustomerToken IssueCustomerToken() =>
        new(protection.CreateProtector(CustomerPurpose).Protect(Guid.NewGuid().ToString("D")));

    [HttpGet("cart")]
    public async Task<ActionResult<List<CartLine>>> GetCartLines([FromQuery] Guid[] ids)
    {
        if (ids.Length > 20)
        {
            return BadRequest();
        }

        return await orders.GetCartLinesAsync(ids);
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<DrinkReceipt>> Checkout(CheckoutViewModel checkout)
    {
        if (!Guid.TryParse(ReadProtectedValue(CustomerPurpose, checkout.CustomerToken), out var customerId))
        {
            return Unauthorized(new { message = "Mã trình duyệt đã hết hiệu lực. Vui lòng thử lại." });
        }

        var orderId = await orders.CheckoutAsync(checkout, customerId);
        var receipt = protection.CreateProtector(ReceiptPurpose).Protect(orderId.ToString("D"));
        return new DrinkReceipt(orderId, $"/do-uong/xac-nhan?receipt={Uri.EscapeDataString(receipt)}");
    }

    [HttpGet("receipt")]
    public IActionResult GetReceipt(string? receipt) =>
        Guid.TryParse(ReadProtectedValue(ReceiptPurpose, receipt), out var orderId)
            ? Ok(new { orderId })
            : NotFound();

    [HttpPost("history")]
    public async Task<ActionResult<List<DrinkOrderDetails>>> GetHistory(DrinkCustomerToken token)
    {
        if (!Guid.TryParse(ReadProtectedValue(CustomerPurpose, token.CustomerToken), out var customerId))
        {
            return Unauthorized();
        }

        var history = await orders.GetHistoryAsync(customerId);
        return history.Select(DrinkOrderDetails.FromOrder).ToList();
    }

    private string? ReadProtectedValue(string purpose, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        try
        {
            return protection.CreateProtector(purpose).Unprotect(value);
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
