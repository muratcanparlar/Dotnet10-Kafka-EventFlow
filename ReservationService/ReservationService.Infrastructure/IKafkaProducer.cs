using System;
using System.Collections.Generic;
using System.Text;

namespace ReservationService.Infrastructure
{
    public interface IKafkaProducer
    {
        Task PublishAsync<T>(string topic, string key,T message);
    }
}
