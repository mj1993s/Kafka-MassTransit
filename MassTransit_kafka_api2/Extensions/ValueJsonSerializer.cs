using System.Text;
using System.Text.Json;
using Confluent.Kafka;

namespace MassTransit_kafka_api2.Extensions
{
    public class ValueJsonSerializer<T> : IAsyncSerializer<T>
    {
        public Task<byte[]> SerializeAsync(T data, SerializationContext context)
        {
            string msgJson = JsonSerializer.Serialize(data);
            return Task.FromResult(Encoding.UTF8.GetBytes(msgJson));
        }
    }
}
