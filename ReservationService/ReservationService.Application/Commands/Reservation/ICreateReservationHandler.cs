using System;
using System.Collections.Generic;
using System.Text;

namespace ReservationService.Application.Commands.Reservation
{
    public interface ICreateReservationHandler
    {
        Task Handle(CreateReservationCommand command);
    }
}
