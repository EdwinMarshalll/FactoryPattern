using FactoryPattern.Models;
using FactoryPattern.Enums;
using FactoryPattern.Interfaces;

namespace FactoryPattern.PaymentServices;

public class BankTransferPaymentProcessor : IPaymentProcessor
{
    public bool CanHandle(PaymentMethod method) => method == PaymentMethod.BankTransfer;

    public Task<PaymentResult> ProcessAsync(PaymentRequest request)
    {
        return Task.FromResult(new PaymentResult(
            true, $"Transferencia procesada: {request.Amount} {request.Currency}"));
    }
}