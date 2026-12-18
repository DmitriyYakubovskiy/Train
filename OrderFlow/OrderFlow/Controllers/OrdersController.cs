using Microsoft.AspNetCore.Mvc;
using OrderFlow.Api.Models;
using OrderFlow.Api.Services;
using OrderFlow.DataAccess.Exceptions;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IOrderItemService _orderItemService;
    private readonly IService<ItemModel> _itemService;

    public OrdersController(IOrderService orderService, IOrderItemService orderItemService, IService<ItemModel> itemService)
    {
        _orderService = orderService;
        _orderItemService = orderItemService;
        _itemService = itemService;
    }

    [HttpPost]
    public async Task<IActionResult> Orders([FromBody] CreateOrderRequest request)
    {
        try
        {
            var id = await _orderService.CreateAsync(request.UserId, request.Items);
            return Ok(id);
        }
        catch (EmptyOrderItemsException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidItemQuantityException ex)
        {
            return BadRequest(new { message = ex.Message, itemId = ex.ItemId, quantity = ex.Quantity });
        }
        catch (DuplicateOrderItemException ex)
        {
            return BadRequest(new { message = ex.Message, itemId = ex.ItemId });
        }
        catch (UnknownItemException ex)
        {
            return BadRequest(new { message = ex.Message, itemId = ex.ItemId });
        }
        catch (InsufficientStockException ex)
        {
            return Conflict(new { message = ex.Message, itemId = ex.ItemId, available = ex.Available, requested = ex.Requested });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder([FromRoute] Guid id)
    {
        return Ok(await _orderService.GetByIdAsync(id));
    }
}

public sealed record CreateOrderRequest
{
    public Guid UserId { get; init; }
    public List<CreateOrderItem> Items { get; init; } = new();
}

public sealed record CreateOrderItem
{
    public Guid ItemId { get; init; }
    public int Quantity { get; init; }
}