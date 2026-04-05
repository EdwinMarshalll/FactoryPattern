using FactoryPattern.Enums;

namespace FactoryPattern.Interfaces;

public interface IPaymentProcessorFactory
{
    IPaymentProcessor Create(PaymentMethod method);
}
