using Event_Booking_Application.Models.Entities;

namespace Event_Booking_Application.Dto.RequestDto
{
    public class Event_BookingDto
    {
        //public int Id { get; set; }
        public required int userID { get; set; }
        public int EventId { get; set; }
        //public BookingsStatus BookingStatus { get; set; }


    }
}
