using OrderFlow.Api.Models;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Enums;
using OrderFlow.DataAccess.Repositories;

namespace OrderFlow.Api.Services;

public class OrderItemService : IOrderItemService
{
    private readonly IOrderItemRepositroy _orderItemRepository;
    private readonly IOrderRepository _orderRepository;

    public OrderItemService(IOrderItemRepositroy itemRepository, IOrderRepository orderRepository)
    {
        _orderItemRepository = itemRepository;
        _orderRepository = orderRepository;
    }

    public async Task<IList<Guid>> CreateAllAsync(List<OrderItemModel> orderItems)
    {
        return await _orderItemRepository.CreateAllAsync(orderItems.Select(x => new OrderItemEntity{
            OrderId = x.OrderId,
            ItemId = x.ItemId,
            Price = x.Price,
            Quantity = x.Quantity,
        }).ToList());
    }

    public async Task<Guid> CreateAsync(OrderItemModel model)
    {
        var entity = new OrderItemEntity
        {
            OrderId = model.OrderId,
            ItemId = model.ItemId,
            Price = model.Price,
            Quantity = model.Quantity
        };
        
        var id = await _orderItemRepository.CreateAsync(entity);
        
        await _orderRepository.SetStatusAsync(model.OrderId, OrderStatus.Reserved);

        return id;
    }

    public async Task<IList<OrderItemModel>> GetAllAsync()
    {
        return (await _orderItemRepository.GetAllAsync()).Select(x => new OrderItemModel
        {
            Id = x.Id,
            OrderId = x.OrderId,
            ItemId = x.ItemId,
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt,
        }).ToList();
    }

    public Task<OrderItemModel?> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}