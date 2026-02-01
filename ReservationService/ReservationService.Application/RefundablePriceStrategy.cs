using ReservationService.Domain.Enum;

namespace ReservationService.Application
{
    public class RefundablePriceStrategy : IPriceStrategy
    {
        public Policy PolicyType => Policy.Refundable;

        public decimal CalculatePrice(DateTime startDate, DateTime endDate, decimal oneDayPrice)
        {
            var roomDays = (endDate - startDate).Days;

            var totalRoomDays = (oneDayPrice * roomDays);

            var refundablePrice = totalRoomDays + (totalRoomDays * 0.20m);

            return refundablePrice;
        }
    }
}
