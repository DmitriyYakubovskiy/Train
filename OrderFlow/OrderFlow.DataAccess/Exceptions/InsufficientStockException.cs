namespace OrderFlow.DataAccess.Exceptions;

public class InsufficientStockException : Exception
{
    public Guid ItemId { get; }
    public int Available { get; }
    public int Requested { get; }

    public InsufficientStockException(Guid itemId, int available, int requested) : base($"Недостаточно товара {itemId}: на складе {available}, требуется {requested}")
    {
        ItemId = itemId;
        Available = available;
        Requested = requested;
    }
}

public class EmptyOrderItemsException : Exception
{
    public EmptyOrderItemsException() : base("Заказ не содержит позиций") { }
}

public class InvalidItemQuantityException : Exception
{
    public Guid ItemId { get; }
    public int Quantity { get; }

    public InvalidItemQuantityException(Guid itemId, int quantity): base($"Некорректное количество товара {itemId}: {quantity}")
    {
        ItemId = itemId;
        Quantity = quantity;
    }
}

public class DuplicateOrderItemException : Exception
{
    public Guid ItemId { get; }

    public DuplicateOrderItemException(Guid itemId) : base($"Товар {itemId} дублируется в заказе")
    {
        ItemId = itemId;
    }
}

public class UnknownItemException : Exception
{
    public Guid ItemId { get; }

    public UnknownItemException(Guid itemId) : base($"Неизвестный товар {itemId}")
    {
        ItemId = itemId;
    }
}