using ReservationService.Domain.Enum;

namespace ReservationService.Application
{
    public class NonRefundablePriceStrategy : IPriceStrategy
    {
        public Policy PolicyType => Policy.NonRefundable;

        public decimal CalculatePrice(DateTime startDate, DateTime endDate, decimal oneDayPrice)
        {
            var roomDays = (endDate - startDate).Days;   
           
            var totalRoomDays = (oneDayPrice * roomDays);

            var refundablePrice = totalRoomDays - (totalRoomDays * 0.10m);

            return refundablePrice;
        }
    }
}
