using Event_Booking_Application.Data;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Dto.REsponseDto;
using Event_Booking_Application.Models.Entities;
using Event_Booking_Application.Response;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Event_Booking_Application.Services
{
    public class Event_BookingServices : IEvent_BookingServices
    {
        private readonly ApplicationDbContext dbcontext;
        public Event_BookingServices(ApplicationDbContext applicationDbContext)
        {
            dbcontext = applicationDbContext;
        }
        public EventBookingResponse GetAllBooking()
        {
            var booking = dbcontext.Events_Booking
                .Include(b => b.Event)
                    .ThenInclude(e => e.Venue)
                .Select(b => new EventBookingResponseDto
                {
                    BookingId = b.Id,
                    EventId = b.EventId,
                    EventName = b.Event.Name,
                    EventDescription = b.Event.Description,
                    EventDate = b.Event.EventDate,
                    VenueAddress = b.Event.Venue != null ? b.Event.Venue.Address : null,
                    VenueName = b.Event.Venue != null ? b.Event.Venue.Name : null,
                })
                .ToList();

            if (booking == null || booking.Count == 0)
            {
                return EventBookingResponse.Error("No bookings found");
            }

            return EventBookingResponse.Success(booking, "Bookings retrieved successfully");
        }
        public EventBookingResponse BookEvent(Event_BookingDto event_BookingDto)
        {
            if (event_BookingDto == null)
            {
                return EventBookingResponse.Error("request body is required");
            }
            var vanue = dbcontext.Events
                .Include(e => e.Venue)
                .FirstOrDefault(e => e.EventId == event_BookingDto.EventId);
            if (vanue == null)
            {
                return EventBookingResponse.Error("Event not found");
            }
            var alreadyBooked = dbcontext.Events_Booking
                .Any(b => b.userID == event_BookingDto.userID && b.EventId == event_BookingDto.EventId);
            if (alreadyBooked)
            {
                return EventBookingResponse.Error("User has already booked this event");
            }

            if (vanue.Status==EventStatus.Canceled)
            {
                return EventBookingResponse.Error("Cannot book a canceled event");
            }
            if (vanue.Status==EventStatus.Completed)
            {
                return EventBookingResponse.Error("Cannot book a completed event");
            }

            var booking = new Event_Booking
            {
                userID = event_BookingDto.userID,
                EventId = event_BookingDto.EventId,
                BookingStatus = BookingsStatus.Booked,

            };
            dbcontext.Events_Booking.Add(booking);
            dbcontext.SaveChanges();
            var eventdetails = new EventBookingResponseDto
            {
                BookingId = booking.Id,
                EventId = vanue.EventId,
                EventName = vanue.Name,
                EventDescription = vanue.Description,
                EventDate = vanue.EventDate,
                VenueName = vanue.Venue.Name,
                VenueAddress = vanue.Venue.Address
            };
            return EventBookingResponse.Success(eventdetails, "Event booked successfully");
        }
        public EventBookingResponse CancelBooking(int id)
        {
            var existingBooking = dbcontext.Events_Booking.Find(id);
            if (existingBooking == null)
            {
                return EventBookingResponse.Error("Booking not found");
            }
            if (existingBooking.BookingStatus == BookingsStatus.Canceled)
            {
                return EventBookingResponse.Error("User already canceled this booking");
            }
            existingBooking.BookingStatus = BookingsStatus.Canceled;
            dbcontext.Events_Booking.Update(existingBooking);
            var cancelBooking = new EventBookingResponseDto
            {
                BookingId = existingBooking.Id,
            };
            dbcontext.SaveChanges();
            return EventBookingResponse.Success(cancelBooking, "Booking canceled successfully");
        }
        public EventBookingResponse GetBookingById(int id)
        {
            var userBooking = dbcontext.Events_Booking.Where(b => b.userID == id).ToList();
            if (!userBooking.Any())
            {
                return EventBookingResponse.Error("No bookings found for the user");
            }

            // Fix: Iterate over userBooking and select event details for each booking
            var bookingDetails = userBooking.Select(booking =>
            {
                var eventInfo = dbcontext.Events
                    .Include(e => e.Venue)
                    .FirstOrDefault(e => e.EventId == booking.EventId);

                return new EventBookingResponseDto
                {
                    BookingId = booking.Id,
                    EventId= eventInfo.EventId,
                    EventName= eventInfo.Name,
                    EventDescription= eventInfo.Description,
                    EventDate= eventInfo.EventDate,
                    VenueName= eventInfo.Venue.Name,
                    VenueAddress= eventInfo.Venue.Address

                   
                };
            }).ToList();

            return EventBookingResponse.Success(bookingDetails, "Event Retrieve Successfully");
        }
        public EventBookingResponse DeleteBookingById(int id)
        {

            var booking = dbcontext.Events_Booking.Find(id);
            if (booking == null)
            {
                return EventBookingResponse.Error("Booking not found");
            }
            dbcontext.Events_Booking.Remove(booking);
            dbcontext.SaveChanges();
            var deleteDetails = new EventBookingResponseDto
            {
                BookingId = booking.Id,
            };
            return EventBookingResponse.Success(deleteDetails,"Booking cancelled successfully");
        }
    }
}
