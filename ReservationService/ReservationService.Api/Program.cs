using ReservationService.Application;
using ReservationService.Application.Commands.Reservation;
using ReservationService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IPriceStrategy, RefundablePriceStrategy>();
builder.Services.AddScoped<IPriceStrategy, NonRefundablePriceStrategy>();
builder.Services.AddScoped<PriceContext>();

builder.Services.AddScoped<ICreateReservationHandler, CreateReservationCommandHandler>();

builder.Services.AddSingleton<IKafkaProducer, KafkaProducer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
