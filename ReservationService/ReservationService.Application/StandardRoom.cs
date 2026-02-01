using System;
using System.Collections.Generic;
using System.Text;

namespace ReservationService.Application
{
    public class StandardRoom :Room
    {
        public override string Category => "Standard";
        public override decimal GetBasePrice => 100.00m;
        public override bool HasMiniBar => false;   
    
    }
}
