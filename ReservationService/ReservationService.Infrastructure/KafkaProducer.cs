using Confluent.Kafka;
using System.Text.Json;

namespace ReservationService.Infrastructure
{
    public class KafkaProducer : IKafkaProducer
    {
        private readonly ProducerConfig _config;

        public KafkaProducer()
        {
            
            _config = new ProducerConfig
            {
                BootstrapServers = "localhost:19092",
                AllowAutoCreateTopics = true
            };
        }
        public async Task PublishAsync<T>(string topic, string key, T message)
        {
            using var producer = new ProducerBuilder<string, string>(_config).Build();
            var jsonMessage = JsonSerializer.Serialize(message);
            var kafkaMessage = new Message<string, string>
            {
                Key = key,
                Value = jsonMessage
            };
            await producer.ProduceAsync(topic, kafkaMessage);
        }
    }
}
