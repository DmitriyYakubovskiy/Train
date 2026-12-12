using Microsoft.AspNetCore.Mvc;
using OrderFlow.Api.Models;
using OrderFlow.Api.Services;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/items")]
public class ItemsController : Controller
{
    private readonly IService<ItemModel> _itemService;

    public ItemsController(IService<ItemModel> itemService)
    {
        _itemService = itemService;
    }

    [HttpGet]
    public async Task<IActionResult> Items()
    {
        return Ok(await _itemService.GetAllAsync());
    }
}



