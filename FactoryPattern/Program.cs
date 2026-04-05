using FactoryPattern.Factories;
using FactoryPattern.Interfaces;
using FactoryPattern.PaymentServices;
using FactoryPattern.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

// Registrar servicios
builder.Services.AddScoped<IPaymentProcessor, CardPaymentProcessor>();
builder.Services.AddScoped<IPaymentProcessor, PayPalPaymentProcessor>();
builder.Services.AddScoped<IPaymentProcessor, BankTransferPaymentProcessor>();
// Si se agrega despues criptomonedas, se registra aqui
// builder.Services.AddScoped<IPaymentProcessor, CryptoPaymentProcessor>();

builder.Services.AddScoped<IPaymentProcessorFactory, PaymentProcessorFactory>();
builder.Services.AddScoped<ICheckoutService, CheckoutService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
