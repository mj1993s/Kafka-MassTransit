
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MassTransit;
using MassTransit_kafka_api2.Extensions;
using MassTransit_kafka_api2.Services;
using Microsoft.AspNetCore.Mvc;
using Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MassTransit_kafka_api2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ITopicProducer<UpdateFlagModel> _topicP;
        //private readonly KafkaProducerService _kService;
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger
            //, KafkaProducerService kService)
            , ITopicProducer<UpdateFlagModel> topicP)
        {
            _logger = logger;
            _topicP = topicP;
            //_kService = kService;
        }

        [HttpPost(Name = "SendData")]
        public async Task<IActionResult> Post([FromBody] UpdateFlagModel model)
        {
            //var validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            //var validationContext = new ValidationContext(model);

            //bool isValid = Validator.TryValidateObject(model, validationContext, validationResults, true);


            //var x = string.Join(", ", validationResults.ToList().Select(s => s.ErrorMessage));
            await _topicP.Produce(model, Pipe.Execute<KafkaSendContext<UpdateFlagModel>>(ctx =>
            {
                ctx.ValueSerializer = new ValueJsonSerializer<UpdateFlagModel>();
            }));

            //await _kService.SendMessageAsync("topic-actionlist2", JsonConvert.SerializeObject(model));

            return Ok("done");
        }

    }
}
