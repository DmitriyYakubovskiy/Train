using OrderFlow.Api.Controllers;
using OrderFlow.Api.Models;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Exceptions;
using OrderFlow.DataAccess.Repositories;

namespace OrderFlow.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemService _orderItemService;
    private readonly IItemRepository _itemRepository;

    public OrderService(IOrderRepository orderRepository, IOrderItemService orderItemService, IItemRepository itemRepository)
    {
        _orderRepository = orderRepository;
        _orderItemService = orderItemService;
        _itemRepository = itemRepository;
    }

    public async Task<Guid> CreateAsync(Guid UserId, List<CreateOrderItem> orderItems)
    {
        try
        {
            if (orderItems.Count == 0) throw new EmptyOrderItemsException();

            foreach (var item in orderItems)
            {
                if (item.Quantity <= 0) throw new InvalidItemQuantityException(item.ItemId, item.Quantity);
            }

            var seen = new HashSet<Guid>();

            foreach (var item in orderItems)
            {
                if (!seen.Add(item.ItemId)) throw new DuplicateOrderItemException(item.ItemId);
            }

            var dictPrices = await _itemRepository.GetPricesByIdsAsync(orderItems.Select(x => x.ItemId).ToList());

            foreach (var item in orderItems)
            {
                if (!dictPrices.TryGetValue(item.ItemId, out var val)) throw new UnknownItemException(item.ItemId);
            }

            var entity = new OrderEntity()
            {
                UserId = UserId,
                OrderItems = orderItems.Select(x => new OrderItemEntity
                {
                    Quantity = x.Quantity,
                    Price = dictPrices[x.ItemId],
                    ItemId = x.ItemId
                }).ToList()
            };

            return (await _orderRepository.CreateAsync(entity));
        }
        catch
        {
            throw;
        }
    }

    public async Task<Guid> CreateAsync(OrderModel model)
    {
        return await CreateAsync(model.UserId, model.OrderItems.Select(x => new CreateOrderItem() { ItemId = x.ItemId, Quantity = x.Quantity}).ToList());
    }

    public async Task<IList<OrderModel>> GetAllAsync()
    {
        return (await _orderRepository.GetAllAsync()).Select(x=> new OrderModel
        {
            Id = x.Id,
            Status = x.Status,
            UserId = x.UserId,
            TotalAmount = x.OrderItems.Sum(x=>x.Price * x.Quantity),
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt,
            OrderItems = x.OrderItems.Select(oi => new OrderItemModel
            {
                Id = oi.Id,
                ItemId = oi.ItemId,
                Quantity = oi.Quantity,
                Price = oi.Price,
                Item = oi.Item != null ? new ItemModel
                {
                    Id = oi.Item.Id,
                    Name = oi.Item.Name,
                    Price = oi.Item.Price,
                    StockQuantity = oi.Item.StockQuantity,
                    Description = oi.Item.Description,
                    CreatedAt = oi.Item.CreatedAt,
                    UpdatedAt = oi.Item.UpdatedAt
                } : null!
            }).ToList()
        }).ToList();
    }

    public async Task<OrderModel?> GetByIdAsync(Guid id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return null!;

        return new OrderModel
        {
            Id = order.Id,
            Status = order.Status,
            UserId = order.UserId,
            TotalAmount = await _orderRepository.GetTotalSumAsync(order.Id) ?? 0,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            OrderItems = order.OrderItems.Select(oi => new OrderItemModel
            {
                Id = oi.Id,
                ItemId = oi.ItemId,
                Quantity = oi.Quantity,
                Price = oi.Price,
                Item = oi.Item != null ? new ItemModel
                {
                    Id = oi.Item.Id,
                    Name = oi.Item.Name,
                    Price = oi.Item.Price,
                    StockQuantity = oi.Item.StockQuantity,
                    Description = oi.Item.Description,
                    CreatedAt = oi.Item.CreatedAt,
                    UpdatedAt = oi.Item.UpdatedAt
                } : null!
            }).ToList()
        };
    }

    public static (int Count, decimal Total) SummarizePaidOrders(IEnumerable<Order> orders)
    {
        int cnt = 0;
        decimal sum = 0;

        foreach(var order in orders.Where(o=>o.IsPaid==true))
        {
            cnt += 1;
            sum += order.Amount;
        }

        return (cnt, sum);
    }
}

public record Order(decimal Amount, bool IsPaid);