using FactoryPattern.Models;
using FactoryPattern.Interfaces;

namespace FactoryPattern.Services
{
    public sealed class CheckoutService : ICheckoutService
    {
        private readonly IPaymentProcessorFactory _factory;

        public CheckoutService(IPaymentProcessorFactory factory)
        {
            _factory = factory;
        }

        public Task<PaymentResult> CheckoutAsync(PaymentRequest request)
        {
            var processor = _factory.Create(request.Method);
            return processor.ProcessAsync(request);
        }
    }
}
