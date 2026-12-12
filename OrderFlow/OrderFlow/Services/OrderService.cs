using OrderFlow.Api.Models;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Enums;
using OrderFlow.DataAccess.Repositories;

namespace OrderFlow.Api.Services;

public class OrderService : IService<OrderModel>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemService _orderItemService;

    public OrderService(IOrderRepository orderRepository, IOrderItemService orderItemService)
    {
        _orderRepository = orderRepository;
        _orderItemService = orderItemService;
    }

    public async Task<Guid> CreateAsync(OrderModel model)
    {
        try
        {
            var entity = new OrderEntity()
            {
                UserId = model.UserId,
                OrderItems = model.OrderItems.Select(x => new OrderItemEntity
                {
                    Quantity = x.Quantity,
                    Price = x.Price,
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
}
