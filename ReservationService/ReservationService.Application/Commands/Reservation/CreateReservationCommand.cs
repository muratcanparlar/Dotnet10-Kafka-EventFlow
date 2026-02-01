using ReservationService.Domain.Enum;
using ReservationService.Infrastructure;

namespace ReservationService.Application.Commands.Reservation
{
    public record CreateReservationCommand(DateTimeOffset StartDate, DateTimeOffset EndDate, Guid GuestId, decimal oneDayPrice, Policy Policy);

   public class CreateReservationCommandHandler : ICreateReservationHandler
    {
        private readonly PriceContext _priceContext;
        private readonly IKafkaProducer _kafkaProducer;
        public CreateReservationCommandHandler(PriceContext priceContext, IKafkaProducer kafkaProducer)
        {
            _priceContext = priceContext;
            _kafkaProducer = kafkaProducer;
        }

        public async Task Handle (CreateReservationCommand command)
        {
            var room=RoomFactory.CreateRoom("Standard");

            var finalPrice = _priceContext.GetPrice(command.Policy, command.StartDate.DateTime, command.EndDate.DateTime, command.oneDayPrice);
            var reservationId = Guid.NewGuid().ToString();  
            // kafka
            await _kafkaProducer.PublishAsync("reservation-confirmed-topic", reservationId, new
            {
                ReservationId = reservationId,
                GuestId = command.GuestId,
                Amount = finalPrice
            });
        }
    }
}
