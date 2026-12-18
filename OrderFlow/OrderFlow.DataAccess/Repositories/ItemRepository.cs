using Microsoft.EntityFrameworkCore;
using OrderFlow.DataAccess.Contexts;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Exceptions;

namespace OrderFlow.DataAccess.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly ApplicationDbContext _dbContext;

    public ItemRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> CreateAsync(ItemEntity entity)
    {
        await _dbContext.Items.AddAsync(entity);
        await _dbContext.SaveChangesAsync();

        return entity.Id;
    }

    public async Task<Dictionary<Guid, decimal>> GetPricesByIdsAsync(List<ItemQuantity> itemQuantities)
    {
        var dictStocks = await _dbContext.Items.Where(x => itemQuantities.Select(x => x.ItemId).Contains(x.Id)).Select(x => new { Id = x.Id, StockQuantity = x.StockQuantity, Price = x.Price}).ToDictionaryAsync(x=>x.Id);

        return dictStocks.ToDictionary(x=>x.Key, x => x.Value.Price);
    }

    public async Task<IList<ItemEntity>> GetAllAsync()
    {
        return await _dbContext.Items.ToListAsync();
    }
    public async Task<ItemEntity?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Items.FindAsync(id);
    }
}

public sealed record ItemQuantity(Guid ItemId, int Quantity);