using ReservationService.Domain.Enum;

namespace ReservationService.Application
{
    public interface IPriceStrategy
    {
        public Policy PolicyType { get; }
        public decimal CalculatePrice(DateTime startDate, DateTime endDate, decimal oneDayPrice);
    }
}
