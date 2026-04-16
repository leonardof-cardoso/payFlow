using PayFlow.Api.Models;
using PayFlow.Api.Providers;
using PayFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Leio as configuracoes que simulam se cada provedor esta disponivel.
builder.Services.Configure<PaymentProviderSettings>(
    builder.Configuration.GetSection("PaymentProviders"));

// Registro as classes no container de injecao de dependencia do .NET.
// Assim o ASP.NET cria as dependencias automaticamente quando precisar.
builder.Services.AddScoped<FastPayProvider>();
builder.Services.AddScoped<SecurePayProvider>();
builder.Services.AddScoped<PaymentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
