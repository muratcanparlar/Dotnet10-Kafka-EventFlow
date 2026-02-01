using System;
using System.Collections.Generic;
using System.Text;

namespace ReservationService.Application
{
    public abstract class Room
    {
        public abstract string Category { get; }
        public abstract decimal GetBasePrice { get; }
        public abstract bool HasMiniBar { get; }
    }
}
