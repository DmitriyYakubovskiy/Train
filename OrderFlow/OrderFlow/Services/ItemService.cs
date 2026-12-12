using OrderFlow.Api.Models;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Repositories;

namespace OrderFlow.Api.Services;

public class ItemService : IService<ItemModel>
{
    private readonly IRepository<ItemEntity> _itemRepository;

    public ItemService(IRepository<ItemEntity> itemRepository)
    {
        _itemRepository = itemRepository;
    }

    public async Task<Guid> CreateAsync(ItemModel model)
    {
        var entity = new ItemEntity
        {
            Name = model.Name,
            Description = model.Description,
            Price = model.Price,
            StockQuantity = model.StockQuantity,
        };

        return await _itemRepository.CreateAsync(entity);
    }

    public async Task<IList<ItemModel>> GetAllAsync()
    {
        return (await _itemRepository.GetAllAsync()).Select(x => new ItemModel
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Price = x.Price,
            StockQuantity = x.StockQuantity,
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt
        }).ToList();
    }

    public async Task<ItemModel?> GetByIdAsync(Guid id)
    {
        var entity =  await _itemRepository.GetByIdAsync(id);
        if (entity is null) return null;

        return new ItemModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            Price = entity.Price,
            StockQuantity = entity.StockQuantity,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }
}
