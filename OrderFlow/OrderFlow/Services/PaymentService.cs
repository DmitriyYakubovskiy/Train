using OrderFlow.Api.Providers;

namespace OrderFlow.Api.Services;

public class PaymentService
{
    private readonly IPaymentProvider _paymentProvider;

    public PaymentService(IPaymentProvider paymentProvider)
    {
        _paymentProvider = paymentProvider;
    }

    public async Task<Guid> PayOrderAsync(Guid orderId, decimal amount)
    {
        return await _paymentProvider.ChargeAsync(orderId, amount);
    }
}