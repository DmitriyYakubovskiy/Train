using OrderFlow.Api.Controllers;
using OrderFlow.Api.Models;

namespace OrderFlow.Api.Services;

public interface IService <T>
{
    public Task<IList<T>> GetAllAsync();
    public Task<T?> GetByIdAsync(Guid id);
    public Task<Guid> CreateAsync(T model);
}

public interface IOrderItemService : IService<OrderItemModel>
{
    public Task<IList<Guid>> CreateAllAsync(List<OrderItemModel> orderItems);
}

public interface IOrderService : IService<OrderModel>
{
    public Task<Guid> CreateAsync(Guid UserId, List<CreateOrderItem> orderItems);
}
