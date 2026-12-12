using Microsoft.AspNetCore.Mvc;
using OrderFlow.Api.Models;
using OrderFlow.Api.Services;
using OrderFlow.DataAccess.Exceptions;

namespace OrderFlow.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : Controller
{
    private readonly IService<OrderModel> _orderService;
    private readonly IOrderItemService _orderItemService;
    private readonly IService<ItemModel> _itemService;

    public OrdersController(IService<OrderModel> orderService, IOrderItemService orderItemService, IService<ItemModel> itemService)
    {
        _orderService = orderService;
        _orderItemService = orderItemService;
        _itemService = itemService;
    }

    [HttpPost]
    public async Task<IActionResult> Orders([FromBody] CreateOrderRequest request)
    {
        if (request.Items.Count <= 0) return BadRequest();

        Dictionary<Guid, decimal> prices = new Dictionary<Guid, decimal>();
        foreach (var i in request.Items)
        {
            if (i.Quantity <= 0) return BadRequest();
            var item = await _itemService.GetByIdAsync(i.ItemId);
            if (item is null) return BadRequest();
            else if (item.StockQuantity - i.Quantity < 0) return BadRequest();
            else if (prices.TryGetValue(item.Id, out decimal value)) return BadRequest();
            else prices[item.Id] = item.Price;
        }

        var order = new OrderModel()
        {
            UserId = request.UserId,
            OrderItems = request.Items.Select(x => new OrderItemModel
            {
                Quantity = x.Quantity,
                ItemId = x.ItemId,
                Price = prices[x.ItemId]
            }).ToList()
        };

        try
        {
            var id = await _orderService.CreateAsync(order);
            return Ok(id);
        }
        catch (InsufficientStockException ex)
        {
            return Conflict(new { message = ex.Message, itemId = ex.ItemId });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder([FromRoute] Guid id)
    {
        return Ok(await _orderService.GetByIdAsync(id));
    }
}

public record CreateOrderRequest
{
    public Guid UserId { get; init; }
    public List<CreateOrderItem> Items { get; init; } = new();
}

public record CreateOrderItem
{
    public Guid ItemId { get; init; }
    public int Quantity { get; init; }
}