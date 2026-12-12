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