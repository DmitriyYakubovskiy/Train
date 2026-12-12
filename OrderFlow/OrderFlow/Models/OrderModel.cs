using OrderFlow.DataAccess.Enums;

namespace OrderFlow.Api.Models;

public class OrderModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItemModel> OrderItems { get; set; } = new List<OrderItemModel>();
}
