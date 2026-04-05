namespace FactoryPattern.Models;

// Record representa un tipo de referencia inmutable que proporciona una sintaxis concisa para definir objetos que contienen datos. En este caso, PaymentResult es un record que tiene dos propiedades: Success (un booleano que indica si el pago fue exitoso) y Message (una cadena que contiene un mensaje relacionado con el resultado del pago). Al ser un record, se beneficia de características como la igualdad basada en valores y la capacidad de crear instancias inmutables de manera sencilla.
public record PaymentResult(bool Success, string Message);