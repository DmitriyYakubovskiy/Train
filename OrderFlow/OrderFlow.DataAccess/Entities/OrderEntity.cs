using OrderFlow.DataAccess.Enums;

namespace OrderFlow.DataAccess.Entities;

public class OrderEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get;set; }
    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItemEntity> OrderItems { get; set; } = new List<OrderItemEntity>();
}
