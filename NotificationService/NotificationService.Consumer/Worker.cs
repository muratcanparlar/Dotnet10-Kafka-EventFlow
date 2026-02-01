using Confluent.Kafka;

namespace NotificationService.Consumer
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IConsumer<string, string> _consumer;
        private readonly IProducer<string, string> _dlqProducer; 
        private readonly string _topic;

        public Worker(ILogger<Worker> logger, IConfiguration configuration)
        {
            _logger = logger;

            var bootstrapServers = configuration.GetValue<string>("KafkaConfig:BootstrapServers");

            var groupId = configuration.GetValue<string>("KafkaConfig:GroupId");

            _topic = configuration.GetValue<string>("KafkaConfig:Topic") ?? "reservation-confirmed-topic";

            var config = new ConsumerConfig
            {
                BootstrapServers = bootstrapServers,
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = false
            };

            _consumer = new ConsumerBuilder<string, string>(config).Build();

            var producerConfig = new ProducerConfig
            {
                BootstrapServers = bootstrapServers
            };

            _dlqProducer = new ProducerBuilder<string, string>(producerConfig).Build();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _consumer.Subscribe(_topic);
            _logger.LogInformation($"Kafka Consumer started. Listening to topic: {_topic}");

            while (!stoppingToken.IsCancellationRequested)
            {
                ConsumeResult<string, string>? result = null;
                try
                {
                    result = _consumer.Consume(stoppingToken);

                    if (result?.Message != null)
                    {
                        _logger.LogInformation("Processing message. Key: {Key}, Partition: {Partition}",
                            result.Message.Key, result.Partition);

                        // --- BUSINESS LOGIC SIMULATION ---
                        if (result.Message.Value.Contains("error"))
                            throw new Exception("Simulated business logic failure!");
                        // -----------------------------

                        _consumer.Commit(result);
                        _logger.LogInformation("Message processed and committed successfully.");
                    }
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning("Consumer cancellation requested. Shutting down...");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message. Routing to DLQ. Error: {Message}", ex.Message);

                    if (result != null)
                    {
                        var dlqMessage = new Message<string, string>
                        {
                            Key = result.Message.Key ?? "no-key",
                            Value = $"{result.Message.Value} | FailedAt: {DateTime.UtcNow} | Reason: {ex.Message}"
                        };

                        await _dlqProducer.ProduceAsync("reservation-confirmed-topic-error", dlqMessage, stoppingToken);
                        _consumer.Commit(result);
                    }
                }
            }
        }

        public override void Dispose()
        {
            _consumer.Close();
            _consumer.Dispose();
            _dlqProducer.Dispose(); 
            base.Dispose();

            GC.SuppressFinalize(this);
        }
    }
}
