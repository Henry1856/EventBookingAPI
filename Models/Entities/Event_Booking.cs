namespace Event_Booking_Application.Models.Entities
{
    public class Event_Booking
    {
        public int Id { get; set; }
        public required int userID { get; set; }

        public DateTime BookingDate { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public BookingsStatus BookingStatus { get; set; }
        //public int UserId { get; set; }

        public User User { get; set; }

        //public List<Event> Events { get; set; }
    }
   public enum BookingsStatus
    {
        Booked,
        Canceled
    }
}
