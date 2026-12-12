using Microsoft.EntityFrameworkCore;
using OrderFlow.DataAccess.Contexts;
using OrderFlow.DataAccess.Entities;

namespace OrderFlow.DataAccess.Repositories;

public class ItemRepository : IRepository<ItemEntity>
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

    public async Task<IList<ItemEntity>> GetAllAsync()
    {
        return await _dbContext.Items.ToListAsync();
    }
    public async Task<ItemEntity?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Items.FindAsync(id);
    }
}
