using Microsoft.AspNetCore.Mvc;
using ResarvationService.Contracts.Reqeuest;
using ReservationService.Application.Commands.Reservation;

namespace ReservationService.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        public readonly ICreateReservationHandler _createReservationHandler;
        public ReservationController(ICreateReservationHandler createReservationHandler)
        {
            _createReservationHandler = createReservationHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] CreateReservation request)
        {
            await _createReservationHandler.Handle(new CreateReservationCommand(request.ResarvationStartDate, request.ResarvationEndDate, request.GuestId, request.OneDayPrice, request.Policy));
            return Ok();
        }
    }
}
