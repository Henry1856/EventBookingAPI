using Event_Booking_Application.Data;
using Event_Booking_Application.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Event_Booking_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Attedance_TrackingController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        public Attedance_TrackingController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

       
        [HttpGet("{eventId}/bookings/count")]
        public IActionResult GetBookingCount(int eventId)
        {
            var bookingCount = dbContext.Events_Booking
                .Count(b => b.EventId == eventId && b.BookingStatus==BookingsStatus.Booked);
            return Ok(new { bookingCount });
        }
     }
}
