using System;
using System.Collections.Generic;
using System.Text;

namespace ReservationService.Application
{
    public class RoomFactory
    {
        public static Room CreateRoom(string category)
        {
            return category switch
            {
                "Standard" => new StandardRoom(),
                "Suite" => new SuiteRoom(),
                _ => throw new ArgumentException($"Room category '{category}' is not recognized.")
            };
        }
    }
}
