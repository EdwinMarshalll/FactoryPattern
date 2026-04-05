using FactoryPattern.Models;
using FactoryPattern.Enums;

namespace FactoryPattern.Interfaces;

// Contrato comun
public interface IPaymentProcessor
{
    bool CanHandle(PaymentMethod method);
    Task<PaymentResult> ProcessAsync(PaymentRequest request);
}
