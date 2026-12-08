
using Confluent.Kafka;
using Calculator14.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Calculator14.Services
{
    public class KafkaConsumerService : BackgroundService
    {
        private readonly string _topic;
        private readonly IConsumer<Null, string> _kafkaConsumer;
        private readonly IHttpClientFactory _clientFactory;

        public KafkaConsumerService(
            IConfiguration config,
            IHttpClientFactory clientFactory)
        {
            var consumerConfig = new ConsumerConfig();

            config.GetSection("Kafka:ConsumerSettings")
                .Bind(consumerConfig);

            _topic = config.GetValue<string>("Kafka:TopicName")
                ?? throw new InvalidOperationException("Kafka topic is not configured");

            _kafkaConsumer = new ConsumerBuilder<Null, string>(
                consumerConfig).Build();

            _clientFactory = clientFactory;
        }

        protected override Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            return Task.Run(
                () => StartConsumerLoop(stoppingToken),
                stoppingToken);
        }

        private async Task StartConsumerLoop(
            CancellationToken cancellationToken)
        {
            _kafkaConsumer.Subscribe(_topic);

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var message = _kafkaConsumer.Consume(cancellationToken);

                    var inputData =
                        JsonSerializer.Deserialize<DataInputVariant>(
                            message.Message.Value);

                    if (inputData == null)
                        continue;

                    double num1 = double.Parse(
                        inputData.Operand_1!,
                        CultureInfo.InvariantCulture);

                    double num2 = double.Parse(
                        inputData.Operand_2!,
                        CultureInfo.InvariantCulture);

                    double result = inputData.Type_operation switch
                    {
                        "Add" => num1 + num2,
                        "Subtract" => num1 - num2,
                        "Multiply" => num1 * num2,
                        "Divide" when num2 != 0 => num1 / num2,
                        _ => throw new InvalidOperationException(
                            "Unknown operation or division by zero")
                    };

                    inputData.Result = result.ToString(
                        CultureInfo.InvariantCulture);

                    var httpClient = _clientFactory.CreateClient();

                    // Адрес Callback настроим после проверки порта приложения.
                    await httpClient.PostAsJsonAsync(
                        "http://localhost:5014/Calculator/Callback",
                        inputData,
                        cancellationToken);

                    Console.WriteLine(
                        $"Kafka message processed: {message.Message.Value}");
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (ConsumeException e)
                {
                    Console.WriteLine($"Kafka error: {e.Error.Reason}");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Processing error: {e.Message}");
                }
            }
        }

        public override void Dispose()
        {
            _kafkaConsumer.Close();
            _kafkaConsumer.Dispose();

            base.Dispose();
        }
    }
}
