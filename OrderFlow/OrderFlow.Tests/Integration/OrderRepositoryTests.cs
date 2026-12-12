using Microsoft.EntityFrameworkCore;
using Npgsql;
using OrderFlow.DataAccess.Contexts;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Exceptions;
using OrderFlow.DataAccess.Repositories;
using Testcontainers.PostgreSql;

namespace OrderFlow.Tests.Integration;

public class OrderRepositoryTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("testdb")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();
    private ApplicationDbContext _dbContextWork = null!;
    private ApplicationDbContext _dbContextTest = null!;

    public async Task DisposeAsync()
    {
        await _dbContextWork.DisposeAsync();
        await _dbContextTest.DisposeAsync();
        await _dbContainer.DisposeAsync();
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        var connectionString = _dbContainer.GetConnectionString();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_dbContainer.GetConnectionString())
            .Options;

        _dbContextWork = new ApplicationDbContext(options);
        _dbContextTest = new ApplicationDbContext(options);

        await _dbContextWork.Database.MigrateAsync();
    }

    [Fact]
    public async Task CreateAsync_WhenSecondItemOutOfStock_RollsBackReservation()
    {
        var item1 = new ItemEntity()
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Item 1",
            Description = "First item",
            Price = 100m,
            StockQuantity = 1,
        };

        var item2 = new ItemEntity()
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            Name = "Item 2",
            Description = "Second item",
            Price = 200m,
            StockQuantity = 0,
        };

        await _dbContextWork.AddRangeAsync(item1, item2);
        await _dbContextWork.SaveChangesAsync();

        var oi1 = new OrderItemEntity
        {
            ItemId = item1.Id,
            Price = item1.Price,
            Quantity = 1,
        };

        var oi2 = new OrderItemEntity
        {
            ItemId = item2.Id,
            Price = item2.Price,
            Quantity = 1,
        };

        var order = new OrderEntity()
        {
            UserId = Guid.NewGuid(),
            OrderItems = {oi1, oi2}
        };

        var repo = new OrderRepository(_dbContextWork);

        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() => repo.CreateAsync(order));

        Assert.Equal(item2.Id, ex.ItemId);
        Assert.Equal(0, ex.Available);
        Assert.Equal(1, ex.Requested);
        Assert.Equal(1, await _dbContextTest.Items.Where(x => x.Id == Guid.Parse("00000000-0000-0000-0000-000000000001")).Select(x=>(int?)x.StockQuantity).FirstOrDefaultAsync() ?? -1);
        Assert.Equal(0, await _dbContextTest.Items.Where(x => x.Id == Guid.Parse("00000000-0000-0000-0000-000000000002")).Select(x => (int?)x.StockQuantity).FirstOrDefaultAsync() ?? -1);
        Assert.Equal(0, await _dbContextTest.Orders.CountAsync());
        Assert.Equal(0, await _dbContextTest.OrderItems.CountAsync());
    }
}
