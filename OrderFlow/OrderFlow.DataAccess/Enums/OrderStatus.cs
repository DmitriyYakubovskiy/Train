namespace OrderFlow.DataAccess.Enums;

public enum OrderStatus
{
    Created,
    Reserved,
    Paid,
    WaitingDelivery,
    Delivered,
    Cancelled
}