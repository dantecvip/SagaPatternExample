using MassTransit;
using SharedMessages.Messages;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMassTransit((x) =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["EventBusSettings:Host"], builder.Configuration["EventBusSettings:VirtualHost"], h =>
        {
            h.Username(builder.Configuration["EventBusSettings:User"] ?? "guest");
            h.Password(builder.Configuration["EventBusSettings:Password"] ?? "guest");
        });
    });
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapPost("/orders", async (OrderDto order, IBus bus) =>
{
    var orderPlacedMessage = new OrderPlaced(order.OrderId, order.Quantity);
    await bus.Publish(orderPlacedMessage);
    return Results.Created($"/orders/{order.OrderId}", orderPlacedMessage);
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "OrderService API v1");
    });
}

app.UseHttpsRedirection();

await app.RunAsync();

internal record OrderDto(Guid OrderId, int Quantity);