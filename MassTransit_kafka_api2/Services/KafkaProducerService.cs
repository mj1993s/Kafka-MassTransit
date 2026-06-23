using Confluent.Kafka;
using MassTransit_kafka_api2.Model;
using Microsoft.Extensions.Options;

namespace MassTransit_kafka_api2.Services
{
    public class KafkaProducerService : IDisposable
    {
        private readonly IProducer<Null, string> _producer;

        public KafkaProducerService()
        {
            var config = new ProducerConfig { BootstrapServers = "localhost:9092,localhost:9093,localhost:9094" };
            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task SendMessageAsync(string topic, string message)
        {
            var kafkaMessage = new Message<Null, string> { Value = message };

            try
            {
                var result = await _producer.ProduceAsync(topic, kafkaMessage);
                Console.WriteLine($"Message sent to {result.TopicPartitionOffset}");

            }
            catch (ProduceException<Null, string> ex)
            {
                Console.WriteLine($"{ex.Error.Reason} Error sending message to Kafka");
            }
        }

        public void Dispose()
        {
            _producer?.Dispose();  // ปิด Kafka Producer อย่างปลอดภัย
        }
    }
}
