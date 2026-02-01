

using ReservationService.Domain.Enum;

namespace ReservationService.Application
{
    public class PriceContext
    {
        public IEnumerable<IPriceStrategy> _strategies { get; set; }
        public PriceContext(IEnumerable<IPriceStrategy> strategies) 
        {
            _strategies=strategies;
        }
        public decimal GetPrice(Policy policyType, DateTime startDate, DateTime endDate, decimal oneDayPrice)
        {
            var strategy =  _strategies.FirstOrDefault(s => s.PolicyType == policyType);
            if (strategy == null)
            {
                throw new NotImplementedException($"Price strategy for policy type {policyType} is not implemented.");
            }
            return strategy.CalculatePrice(startDate, endDate, oneDayPrice);
        }

    }
}
