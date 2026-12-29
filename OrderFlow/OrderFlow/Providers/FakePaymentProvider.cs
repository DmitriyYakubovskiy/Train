using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace OrderFlow.Api.Providers;

public class FakePaymentProvider : IPaymentProvider
{
    public int CountWriteOffs { get; private set; } = 0;
    public int CountCalls { get; private set; } = 0;
    public Guid LastAddedPaymentId { get; private set; }
    private Dictionary<Guid, Guid> keys = new Dictionary<Guid, Guid>();

    public Task<Guid> ChargeAsync(Guid orderId, decimal amount)
    {
        CountCalls += 1;
        if(!keys.TryGetValue(orderId, out var val))
        {
            keys.Add(orderId, Guid.NewGuid());
            LastAddedPaymentId = keys[orderId];
            CountWriteOffs += 1;
            throw new TimeoutException();
        }
        else
        {
            return Task.FromResult(val);
        }
    }
}

public interface IPaymentProvider
{
    public Task<Guid> ChargeAsync(Guid orderId, decimal amount);
}