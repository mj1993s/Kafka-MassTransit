
using Confluent.Kafka;
using MassTransit;
using MassTransit_kafka_api2.Extensions;
using MassTransit_kafka_api2.Model;
using MassTransit_kafka_api2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Model;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ApiBehaviorOptions>(options => {
    options.SuppressModelStateInvalidFilter = true;
});

// Add services to the container. 

builder.Services.AddMassTransitKafka(builder.Configuration);
builder.Services.AddSingleton<KafkaProducerService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

//await app.Services.GetRequiredService<IBusControl>()
//    .StartAsync(new CancellationTokenSource(TimeSpan.FromSeconds(10)).Token);

app.Run();
