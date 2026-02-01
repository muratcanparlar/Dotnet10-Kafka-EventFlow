using ReservationService.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResarvationService.Contracts.Reqeuest
{
    public class CreateReservation
    {
        public Guid GuestId { get; set; }
        public  int PropertyId { get; set; }
        public DateTimeOffset ResarvationStartDate { get; set; }
        public DateTimeOffset ResarvationEndDate { get; set; }
        public decimal OneDayPrice { get; set; }

        public Policy Policy { get; set; }
    }
}
