using OrderFlow.Api.Services;
using System.Collections;

namespace OrderFlow.Tests.Integration;

public class OrderServiceTests
{
    [Fact]
    public void SummarizePaidOrders_Test()
    {
        var orders = new List<Order>
        {
            new Order(100.50m, true),
            new Order(250.00m, true),
            new Order(75.25m, false),
            new Order(300.00m, true),
            new Order(50.00m, false),
        };

        var countingOrders = new CountingEnumerable<Order>(orders);

        var res = OrderService.SummarizePaidOrders(countingOrders);


        Assert.Equal(1, countingOrders.EnumeratorCalls);
        Assert.Equal((3, 650.50m), res);
    }
}

public sealed class CountingEnumerable<T> : IEnumerable<T>
{
    public IEnumerable<T> _values;
    public int EnumeratorCalls { get; set; }

    public CountingEnumerable(IEnumerable<T> values)
    {
        _values = values;
    }

    public IEnumerator<T> GetEnumerator()
    {
        EnumeratorCalls++;
        return _values.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
