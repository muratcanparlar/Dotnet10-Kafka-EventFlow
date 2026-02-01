using System;
using System.Collections.Generic;
using System.Text;

namespace ReservationService.Application
{
    public class SuiteRoom : Room
    {
        public override string Category => "Suite";
        public override decimal GetBasePrice => 250.00m;
        public override bool HasMiniBar => true;
    }
}
