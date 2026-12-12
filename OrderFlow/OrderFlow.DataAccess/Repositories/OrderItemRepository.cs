using Microsoft.EntityFrameworkCore;
using OrderFlow.DataAccess.Contexts;
using OrderFlow.DataAccess.Entities;

namespace OrderFlow.DataAccess.Repositories;

public class OrderItemRepository : IOrderItemRepositroy
{
    private readonly ApplicationDbContext _dbContext;

    public OrderItemRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IList<Guid>> CreateAllAsync(IList<OrderItemEntity> orderItems)
    {
        await _dbContext.AddRangeAsync(orderItems);
        await _dbContext.SaveChangesAsync();

        return orderItems.Select(x => x.Id).ToList();
    }

    public async Task<Guid> CreateAsync(OrderItemEntity entity)
    {
        await _dbContext.OrderItems.AddAsync(entity);
        await _dbContext.SaveChangesAsync();

        return entity.Id;
    }

    public async Task<IList<OrderItemEntity>> GetAllAsync()
    {
        return await _dbContext.OrderItems.ToListAsync();
    }
    public async Task<OrderItemEntity?> GetByIdAsync(Guid id)
    {
        return await _dbContext.OrderItems.FindAsync(id);
    }
}