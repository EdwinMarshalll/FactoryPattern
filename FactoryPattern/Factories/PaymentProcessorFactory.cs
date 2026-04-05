using FactoryPattern.Enums;
using FactoryPattern.Interfaces;

namespace FactoryPattern.Factories;

// sealed indica que esta clase no puede ser heredada, lo que es útil para garantizar que la implementación de la fábrica no sea modificada a través de la herencia.
public sealed class PaymentProcessorFactory : IPaymentProcessorFactory
{
    private readonly IEnumerable<IPaymentProcessor> _processors;

    public PaymentProcessorFactory(IEnumerable<IPaymentProcessor> processors)
    {
        _processors = processors;
    }

    public IPaymentProcessor Create(PaymentMethod method)
    {
        // Obtenemos el procesador adecuado para el método de pago solicitado utilizando LINQ para buscar en la colección de procesadores registrados.
        var processor = _processors.FirstOrDefault(p => p.CanHandle(method));

        return processor ?? throw new NotSupportedException($"No existe un procesador para el metodo {method}");
    }
}
