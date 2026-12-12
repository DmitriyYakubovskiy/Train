using DotNetLab.Testing.Day005.Orders;

namespace DotNetLab.Tests.Day005.Orders.Tests;
    
public class OrderServiceTests
{
    [Theory]
    [InlineData(OrderStatus.Created, true, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Reserved, true, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Paid, false, OrderStatus.Paid)]
    [InlineData(OrderStatus.WaitingDelivery, false, OrderStatus.WaitingDelivery)]
    [InlineData(OrderStatus.Delivered, false, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled, false, OrderStatus.Cancelled)]
    public void Cancel_ReturnsCorrectResult(OrderStatus status, bool expected, OrderStatus nextStatusExpected)
    {
        var service = new OrderService();
        var order = new Order { Id = 1, Status = status };

        bool result = service.Cancel(order);

        Assert.Equal(expected, result);
        Assert.Equal(nextStatusExpected, order.Status);
    }
}
