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

public interface IOrderItemRepositroy : IRepository<OrderItemEntity>
{
    public Task<IList<Guid>> CreateAllAsync(IList<OrderItemEntity> orderItems);
}