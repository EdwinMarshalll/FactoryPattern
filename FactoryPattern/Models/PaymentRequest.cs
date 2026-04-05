using FactoryPattern.Enums;

namespace FactoryPattern.Models;

// Record representa un tipo de referencia inmutable que proporciona una sintaxis concisa para definir objetos que son principalmente portadores de datos. En este caso, PaymentRequest es un record que contiene tres propiedades: Amount, Method y Currency. Al ser un record, se beneficia de características como la igualdad basada en el valor y la capacidad de crear copias con modificaciones utilizando la sintaxis with.
public record PaymentRequest(decimal Amount, PaymentMethod Method, string Currency);