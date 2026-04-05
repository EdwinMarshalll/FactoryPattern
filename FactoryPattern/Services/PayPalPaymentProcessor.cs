using FactoryPattern.Models;
using FactoryPattern.Enums;
using FactoryPattern.Interfaces;

namespace FactoryPattern.PaymentServices;

public class PayPalPaymentProcessor : IPaymentProcessor
{
    public bool CanHandle(PaymentMethod method) => method == PaymentMethod.PayPal;

    public Task<PaymentResult> ProcessAsync(PaymentRequest request)
    {
        return Task.FromResult(new PaymentResult(true, 
            $"Pago con PayPal procesado {request.Amount} {request.Currency}"));
    }
}
