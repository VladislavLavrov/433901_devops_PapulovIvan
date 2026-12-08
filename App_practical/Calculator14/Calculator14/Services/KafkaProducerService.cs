using Confluent.Kafka;
using System;
using System.Threading.Tasks;

namespace Calculator14.Services
{
    public class KafkaProducerService<K, V>
    {
        private readonly IProducer<K, V> kafkaHandle;

        public KafkaProducerService(KafkaProducerHandler handle)
        {
            kafkaHandle = new DependentProducerBuilder<K, V>(
                handle.Handle
            ).Build();
        }

        public Task<DeliveryResult<K, V>> ProduceAsync(
            string topic,
            Message<K, V> message)
            => kafkaHandle.ProduceAsync(topic, message);

        public void Produce(
            string topic,
            Message<K, V> message,
            Action<DeliveryReport<K, V>>? deliveryHandler = null)
            => kafkaHandle.Produce(topic, message, deliveryHandler);

        public void Flush(TimeSpan timeout)
            => kafkaHandle.Flush(timeout);
    }
}