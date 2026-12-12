using Microsoft.EntityFrameworkCore;
using OrderFlow.DataAccess.Contexts;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Enums;
using OrderFlow.DataAccess.Exceptions;

namespace OrderFlow.DataAccess.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _dbContext;
    public OrderRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> CreateAsync(OrderEntity entity)
    {
        await using var tx = await _dbContext.Database.BeginTransactionAsync();

        try
        {
            var orderItemsDict = entity.OrderItems.ToDictionary(x => x.ItemId);
            var items = await _dbContext.Items.Where(i => (entity.OrderItems.Select(x => x.ItemId).ToList()).Contains(i.Id)).ToListAsync();

            foreach (var oi in entity.OrderItems)
            {
                var rows = await _dbContext.Items.Where(i => i.Id == oi.ItemId && i.StockQuantity >= oi.Quantity).ExecuteUpdateAsync(setters => setters.SetProperty(i => i.StockQuantity, i => i.StockQuantity - oi.Quantity));

                if (rows == 0)
                {
                    var currentStock = await _dbContext.Items.AsNoTracking().Where(i => i.Id == oi.ItemId).Select(i => (int?)i.StockQuantity).FirstOrDefaultAsync() ?? 0;

                    throw new InsufficientStockException(
                        oi.ItemId,
                        currentStock,
                        oi.Quantity
                    );
                }
            }

            await _dbContext.Orders.AddAsync(entity);

            entity.Status = OrderStatus.Reserved;

            await _dbContext.SaveChangesAsync();

            await tx.CommitAsync();

            return entity.Id;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<IList<OrderEntity>> GetAllAsync()
    {
        return await _dbContext.Orders.Include(x=>x.OrderItems).ThenInclude(x=>x.Item).ToListAsync();
    }

    public async Task<OrderEntity?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Orders.Include(x => x.OrderItems).ThenInclude(x => x.Item).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<decimal?> GetTotalSumAsync(Guid orderId)
    {
        return await _dbContext.OrderItems.Where(x => x.OrderId == orderId).SumAsync(x => x.Price * x.Quantity);
    }

    public async Task<bool> SetStatusAsync(Guid id, OrderStatus status)
    {
        var order = await GetByIdAsync(id);
        if (order is null) return false;

        order.Status = status;
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
