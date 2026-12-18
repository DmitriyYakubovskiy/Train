using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Enums;

namespace OrderFlow.DataAccess.Repositories;

public interface IRepository <T>
{
    public Task<IList<T>> GetAllAsync();
    public Task<T?> GetByIdAsync(Guid id);
    public Task<Guid> CreateAsync(T entity);
}

public interface IOrderRepository : IRepository<OrderEntity>
{
    public Task<bool> SetStatusAsync(Guid id, OrderStatus status);
    public Task<decimal?> GetTotalSumAsync(Guid id);
}

public interface IOrderItemRepository : IRepository<OrderItemEntity>
{
    public Task<IList<Guid>> CreateAllAsync(IList<OrderItemEntity> orderItems);
}

public interface IItemRepository : IRepository<ItemEntity>
{
    public Task<Dictionary<Guid, decimal>> GetPricesByIdsAsync(List<ItemQuantity> itemQuantities);
}