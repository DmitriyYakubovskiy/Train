using OrderFlow.Api.Providers;
using OrderFlow.Api.Services;

namespace OrderFlow.Tests.Integration;

public class PaymentServiceTests
{
    [Fact]
    public async Task PayOrderAsync_Test()
    {
        FakePaymentProvider paymentProvider = new FakePaymentProvider();
        PaymentService paymentService1 = new PaymentService(paymentProvider);

        Guid orderId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        decimal amount = 10000;

        var res1 = await TryPayOrderAsync(paymentService1, orderId, amount);
        var paymentId = paymentProvider.LastAddedPaymentId;

        PaymentService paymentService2 = new PaymentService(paymentProvider);
        var res2 = await TryPayOrderAsync(paymentService2, orderId, amount);

        Assert.NotNull(res1.Error);
        Assert.Null(res1.PaymentId);
        Assert.Null(res2.Error);
        Assert.NotNull(res2.PaymentId);
        Assert.NotEqual(Guid.Empty, paymentId);
        Assert.Equal(paymentId, res2.PaymentId);
        Assert.Equal(2, paymentProvider.CountCalls);
        Assert.Equal(1, paymentProvider.CountWriteOffs);
    }

    private async Task<(Guid? PaymentId, TimeoutException? Error)> TryPayOrderAsync(PaymentService paymentService, Guid orderId, decimal amount)
    {
        try
        {
            var res = await paymentService.PayOrderAsync(orderId, amount);

            return (res, null);
        }
        catch (TimeoutException ex)
        {
            return (null, ex);
        }
    }
}