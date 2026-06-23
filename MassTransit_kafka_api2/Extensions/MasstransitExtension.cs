using Confluent.Kafka;
using MassTransit;
using MassTransit_kafka_api2.Model;
using MassTransit_kafka_api2.Models;
using MassTransit_kafka_api2.Services;
using Model;

namespace MassTransit_kafka_api2.Extensions
{
    public static class MasstransitExtension
    {
        public static IServiceCollection AddMassTransitKafka(this IServiceCollection services, IConfiguration configuration)
        {
            var kafkaSetttings = configuration.GetSection("Kafka").Get<KafkaSettings>();

            services.AddMassTransit(x =>
            {
                x.UsingInMemory((context, cfg) => { cfg.ConfigureEndpoints(context); });
                
                x.AddRider(rider =>
                {
                    //rider.AddConsumer<ActionListService>(); 
                    rider.AddProducer<UpdateFlagModel>(kafkaSetttings.ActionList.TopicName);

                    //rider.AddConsumer<BenefitService>();
                    //rider.AddProducer<SiftRequestModel>(kafkaSetttings.Sift.TopicName);

                    rider.UsingKafka((context, k) =>
                    {
                        k.Host(kafkaSetttings.BrokerUrl, (cfg) =>
                        {
                            //cfg.UseSasl(sasl =>
                            //{
                            //    sasl.Username = "";
                            //    sasl.Password = "password";
                            //    sasl.SecurityProtocol = SecurityProtocol.SaslSsl;
                            //    sasl.Mechanism = SaslMechanism.Plain;
                                
                            //});
                        });

                        //k.TopicEndpoint<UpdateFlagModel>(kafkaSetttings.ActionList.TopicName
                        //    , kafkaSetttings.ActionList.ConsumerGroup, e =>
                        //{
                        //    //e.CreateIfMissing(cfg =>
                        //    //{
                        //    //    cfg.NumPartitions = 1;
                        //    //    cfg.ReplicationFactor = 1;
                        //    //});
                        //    //e.GroupInstanceId = "group-actionlist";
                        //    e.CheckpointInterval = TimeSpan.FromSeconds(5);
                        //    e.AutoOffsetReset = AutoOffsetReset.Earliest;
                        //    e.EnableAutoOffsetStore = false;
                        //    e.AutoStart = true;

                        //    e.ConfigureConsumer<ActionListService>(context);
                        //});

                        //k.TopicEndpoint<SiftRequestModel>(kafkaSetttings.Sift.TopicName
                        //   , kafkaSetttings.ActionList.ConsumerGroup, e =>
                        //   {
                        //       //e.CreateIfMissing(cfg =>
                        //       //{
                        //       //    cfg.NumPartitions = 1;
                        //       //    cfg.ReplicationFactor = 1;
                        //       //});
                        //       //e.GroupInstanceId = "group-actionlist";
                        //       e.CheckpointInterval = TimeSpan.FromSeconds(5);
                        //       e.AutoOffsetReset = AutoOffsetReset.Earliest;
                        //       e.EnableAutoOffsetStore = false;
                        //       e.AutoStart = true;

                        //       e.ConfigureConsumer<BenefitService>(context);
                        //   });
                    });
                   
                });

            });

            return services;
        }
    }
}
