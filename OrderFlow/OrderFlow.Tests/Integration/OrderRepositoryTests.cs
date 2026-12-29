using Microsoft.EntityFrameworkCore;
using Npgsql;
using OrderFlow.DataAccess.Contexts;
using OrderFlow.DataAccess.Entities;
using OrderFlow.DataAccess.Enums;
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
    private ApplicationDbContext _dbContextWork1 = null!;
    private ApplicationDbContext _dbContextWork2 = null!;
    private ApplicationDbContext _dbContextTest = null!;

    public async Task DisposeAsync()
    {
        await _dbContextWork1.DisposeAsync();
        await _dbContextWork2.DisposeAsync();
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

        _dbContextWork1 = new ApplicationDbContext(options);
        _dbContextWork2 = new ApplicationDbContext(options);
        _dbContextTest = new ApplicationDbContext(options);

        await _dbContextWork1.Database.MigrateAsync();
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

        await _dbContextWork1.AddRangeAsync(item1, item2);
        await _dbContextWork1.SaveChangesAsync();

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
            OrderItems = {oi2, oi1}
        };

        var repo = new OrderRepository(_dbContextWork1);

        var ex = await Assert.ThrowsAsync<InsufficientStockException>(() => repo.CreateAsync(order));

        Assert.Equal(item2.Id, ex.ItemId);
        Assert.Equal(0, ex.Available);
        Assert.Equal(1, ex.Requested);
        Assert.Equal(1, await _dbContextTest.Items.Where(x => x.Id == item1.Id).Select(x=>(int?)x.StockQuantity).FirstOrDefaultAsync() ?? -1);
        Assert.Equal(0, await _dbContextTest.Items.Where(x => x.Id == item2.Id).Select(x => (int?)x.StockQuantity).FirstOrDefaultAsync() ?? -1);
        Assert.Equal(0, await _dbContextTest.Orders.CountAsync());
        Assert.Equal(0, await _dbContextTest.OrderItems.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_WhenTwoOrdersCompeteForLastUnit_OnlyOneSucceeds()
    {
        var item1 = new ItemEntity()
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            Name = "Item 1",
            Description = "First item",
            Price = 100m,
            StockQuantity = 1,
        };

        await _dbContextWork1.AddAsync(item1);

        await _dbContextWork1.SaveChangesAsync();

        var oi1 = new OrderItemEntity
        {
            ItemId = item1.Id,
            Price = item1.Price,
            Quantity = 1,
        };

        var oi2 = new OrderItemEntity
        {
            ItemId = item1.Id,
            Price = item1.Price,
            Quantity = 1,
        };

        var order1 = new OrderEntity()
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
            UserId = Guid.NewGuid(),
            OrderItems = { oi1}
        };

        var order2 = new OrderEntity()
        {
            Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
            UserId = Guid.NewGuid(),
            OrderItems = { oi2 }
        };

        var repo1 = new OrderRepository(_dbContextWork1);
        var repo2 = new OrderRepository(_dbContextWork2);

        var task1 = TryReserveAsync(repo1, order1);
        var task2 = TryReserveAsync(repo2, order2);

        var result = await Task.WhenAll([task1, task2]);

        var success = Assert.Single(result, x => x.OrderId != null && x.Error == null);
        var failure = Assert.Single(result, x => x.OrderId == null && x.Error != null);

        Assert.Equal(item1.Id, failure.Error.ItemId);

        var itemRepo = new ItemRepository(_dbContextTest);
        var itemTest = await itemRepo.GetByIdAsync(item1.Id);

        Assert.Equal(0, itemTest.StockQuantity);

        var failedId = success.OrderId == order1.Id ? order2.Id : order1.Id;

        var repo3 = new OrderRepository(_dbContextTest);
        var orderSuccess = await repo3.GetByIdAsync(success.OrderId.Value);
        var orderFail = await repo3.GetByIdAsync(failedId);

        Assert.NotNull(orderSuccess);
        Assert.Equal(1, orderSuccess.OrderItems.Count);
        Assert.NotNull(orderSuccess.OrderItems.Where(x => x.ItemId == item1.Id).FirstOrDefault());
        Assert.Equal(1, orderSuccess.OrderItems.Where(x => x.ItemId == item1.Id).FirstOrDefault().Quantity);
        Assert.Null(orderFail);
        Assert.Contains(success.OrderId.Value, new[] { order1.Id, order2.Id });
        Assert.Equal(OrderStatus.Reserved, orderSuccess.Status);
    }

    private async Task<(Guid? OrderId, InsufficientStockException? Error)> TryReserveAsync(OrderRepository repo, OrderEntity order)
    {
        try
        {
            var res = await repo.CreateAsync(order);

            return (res, null);
        }
        catch(InsufficientStockException ex)
        {
            return (null, ex);
        }
    }
}
