
using System.ComponentModel.DataAnnotations;
using MassTransit;
using MassTransit_kafka_api2.Extensions;
using MassTransit_kafka_api2.Models;
using Model;
using Newtonsoft.Json;

namespace MassTransit_kafka_api2.Services
{
    public class ActionListService : IConsumer<UpdateFlagModel>
    {
        private readonly ITopicProducer<SiftRequestModel> _topicP;

        public ActionListService(ITopicProducer<SiftRequestModel> topicP)
        { _topicP = topicP; }
        public async Task Consume(ConsumeContext<UpdateFlagModel> context)
        { 

            Console.WriteLine($"A Data: {JsonConvert.SerializeObject(context.Message)}");


            var validate = ValidateModelExtension.Validate(context.Message);
            var data = new SiftRequestModel { csn = context.Message.csn, msg = "done" };

            if (!validate.IsValid)
            {
                data.msg = string.Join(", ", validate.Results.ToList().Select(s => s.ErrorMessage));

            }
            await _topicP.Produce(data);
            
            
            await context.ConsumeCompleted;
        }
    }
}
