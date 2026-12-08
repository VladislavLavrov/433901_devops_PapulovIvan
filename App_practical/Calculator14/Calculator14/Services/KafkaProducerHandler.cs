using Confluent.Kafka;
using Microsoft.Extensions.Configuration;

namespace Calculator14.Services
{
    public class KafkaProducerHandler : IDisposable
    {
        private readonly IProducer<byte[], byte[]> kafkaProducer;

        public KafkaProducerHandler(IConfiguration config)
        {
            var conf = new ProducerConfig();

            config.GetSection("Kafka:ProducerSettings").Bind(conf);

            kafkaProducer = new ProducerBuilder<byte[], byte[]>(conf).Build();
        }

        public Handle Handle => kafkaProducer.Handle;

        public void Dispose()
        {
            kafkaProducer.Flush();
            kafkaProducer.Dispose();
        }
    }
}