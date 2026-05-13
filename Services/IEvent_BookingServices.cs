using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Response;

namespace Event_Booking_Application.Services
{
    public interface IEvent_BookingServices
    {
        EventBookingResponse GetAllBooking();
        public EventBookingResponse BookEvent( Event_BookingDto event_BookingDto);
        public EventBookingResponse CancelBooking(int id);
        public EventBookingResponse GetBookingById(int id);
        public EventBookingResponse DeleteBookingById(int id);




    }
}