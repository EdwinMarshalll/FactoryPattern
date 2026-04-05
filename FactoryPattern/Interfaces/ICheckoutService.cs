using FactoryPattern.Models;

namespace FactoryPattern.Interfaces;

public interface ICheckoutService
{
    Task<PaymentResult> CheckoutAsync(PaymentRequest request);
}
