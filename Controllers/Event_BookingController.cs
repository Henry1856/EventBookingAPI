using Event_Booking_Application.Data;
using Event_Booking_Application.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Event_Booking_Application.Dto.REsponseDto;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Dto.ResponseDto;
using Event_Booking_Application.Services;

namespace Event_Booking_Application.Controllers
{
    //[Authorize(Policy = "UserOnly")]
    [Route("api/[controller]")]
    [ApiController]
    public class Event_BookingController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IEvent_BookingServices service;
        public Event_BookingController(ApplicationDbContext dbContext, IEvent_BookingServices event_BookingServices)
        {
            this.dbContext= dbContext;
            service = event_BookingServices;
        }
        [HttpGet]
        public IActionResult GetAllBookings()
        {
            var response = service.GetAllBooking();
            return Ok(response);
            //var allBookings = dbContext.Events_Booking.ToList();
            //return Ok(allBookings);
        }

        [HttpPost]
        public IActionResult BookEvent([FromBody]Event_BookingDto event_BookingDto)
        {
            var response = service.BookEvent( event_BookingDto);
            return Ok(response);
            //if (event_BookingDto == null)
            //{
            //    return BadRequest("request body is required");
            //}
            //var vanue=dbContext.Events
            //    .Include(e => e.Venue)
            //    .FirstOrDefault(e => e.EventId == event_BookingDto.EventId);
            //if(vanue == null)
            //{
            //    return NotFound("Event not found");
            //}
            //var alreadyBooked = dbContext.Events_Booking
            //    .Any(b => b.userID == event_BookingDto.userID && b.EventId == event_BookingDto.EventId);
            //if (alreadyBooked)
            //{
            //    return Conflict("User has already booked this event");
            //}
            
            //if(vanue.Status==EventStatus.Canceled)
            //{
            //    return BadRequest("Cannot book a canceled event");
            //}
            //if(vanue.Status==EventStatus.Completed)
            //{
            //    return BadRequest("Cannot book a completed event");
            //}

            //var booking = new Event_Booking
            //{
            //    userID = event_BookingDto.userID,
            //    EventId = event_BookingDto.EventId,
            //    BookingStatus = BookingsStatus.Booked,

            //};
            //dbContext.Events_Booking.Add(booking);
            //dbContext.SaveChanges();
            //var eventdetails = new EventBookingResponseDto
            //{
            //    BookingId = booking.Id,
            //    EventId = vanue.EventId,
            //    EventName = vanue.Name,
            //    EventDescription = vanue.Description,
            //    EventDate = vanue.EventDate,
            //    VenueName = vanue.Venue.Name,
            //    VenueAddress = vanue.Venue.Address
            //};
            //return Ok(eventdetails);
            

        }
        [HttpGet]
        [Route("GetBookingById")]
        public IActionResult GetAllBookings(int id)
        {
            var response=service.GetBookingById(id);
            return Ok(response);
            //var userBooking = dbContext.Events_Booking.Where(b => b.userID == id).ToList();
            //if (!userBooking.Any())
            //{
            //    return NotFound("No bookings found for the user");
            //}
            //var bookingDetails = userBooking.Select(booking =>
            //{
            //    var eventInfo = dbContext.Events
            //        .Include(e => e.Venue)
            //        .FirstOrDefault(e => e.EventId == booking.EventId);
              
            //    return new EventBookingResponseDto
            //    {
            //        BookingId = booking.Id,
            //        EventId = eventInfo.EventId,
            //        EventName = eventInfo.Name,
            //        EventDescription = eventInfo.Description,
            //        EventDate = eventInfo.EventDate,
            //        VenueName = eventInfo.Venue.Name,
            //        VenueAddress = eventInfo.Venue.Address
            //    };
            //});
            //return Ok(bookingDetails);


           



        }
        [HttpPut("CancelBooking")]
        public IActionResult CancelBooking(int id, [FromBody] CancelEventResponseDto cancelEventDto)
        {
            var response = service.CancelBooking(id);
                 return Ok(response); 
            //var existingBooking = dbContext.Events_Booking.Find(id);
            //if(existingBooking == null)
            //{
            //    return NotFound("Booking not found");
            //}
            //if(existingBooking.BookingStatus == BookingsStatus.Canceled)
            //{
            //    return BadRequest("User already canceled this booking");
            //}
            //existingBooking.BookingStatus = BookingsStatus.Canceled;
            //dbContext.Events_Booking.Update(existingBooking);
            //dbContext.SaveChanges();
            //return Ok("Booking canceled successfully");
            


        }

        [HttpDelete]
        [Route("deleteBooking")]
        public IActionResult DeleteBooking(int id)
        {
            var response = service.DeleteBookingById(id);
            return Ok(response);
            //var booking = dbContext.Events_Booking.Find(id);
            //if (booking == null)
            //{
            //    return NotFound("Booking not found");
            //}
            //dbContext.Events_Booking.Remove(booking);
            //dbContext.SaveChanges();
            //return Ok("Booking cancelled successfully");
        }


    }

}
