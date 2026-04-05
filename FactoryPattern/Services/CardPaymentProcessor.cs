using FactoryPattern.Models;
using FactoryPattern.Enums;
using FactoryPattern.Interfaces;

namespace FactoryPattern.PaymentServices;

public class CardPaymentProcessor : IPaymentProcessor
{
    public bool CanHandle(PaymentMethod method) => method == PaymentMethod.Card;

    public Task<PaymentResult> ProcessAsync(PaymentRequest request)
    {
        // Supongamos que aquí se implementa la lógica real de procesamiento de pagos con tarjeta.

        // Regresamos un resultado simulado para fines de demostración.
        var result = new PaymentResult(true, $"Pago con tarjeta procesado: {request.Amount} {request.Currency}");
        return Task.FromResult(result);
    }
}
