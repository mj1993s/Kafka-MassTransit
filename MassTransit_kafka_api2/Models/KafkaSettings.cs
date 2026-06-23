namespace MassTransit_kafka_api2.Model
{
    public class KafkaSettings
    {
        public string BrokerUrl { get; set; } = string.Empty;
        public KafkaTopicSetting ActionList { get; set; } 
        public KafkaTopicSetting Sift { get; set; } 

    }

    public class KafkaTopicSetting
    {
        public string TopicName { get; set; } = string.Empty;
        public string ConsumerGroup { get; set; } = string.Empty;
    }
}
