namespace DotNetLab.Testing.Day005.Orders;


public class OrderService
{
    public bool Cancel(Order order)
    {
        if (new OrderStatus[] { OrderStatus.Created, OrderStatus.Reserved }.Contains(order.Status))
        {
            order.Status = OrderStatus.Cancelled;
            return true;
        }

        return false;
    }
}