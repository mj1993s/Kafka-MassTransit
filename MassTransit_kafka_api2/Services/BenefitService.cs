using MassTransit;
using MassTransit_kafka_api2.Models;
using Newtonsoft.Json;

namespace MassTransit_kafka_api2.Services
{
    public class BenefitService : IConsumer<SiftRequestModel>
    {
        public async Task Consume(ConsumeContext<SiftRequestModel> context)
        {
            Console.WriteLine($"B Data: {JsonConvert.SerializeObject(context.Message)}"); 
            await context.ConsumeCompleted;
        }
    }
}
