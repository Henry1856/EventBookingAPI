namespace Event_Booking_Application.Dto.REsponseDto
{
    public class EventBookingResponseDto
    {
        public int BookingId { get; set; }
        public int EventId { get; set; }
        public string? EventName { get; set; }
        public string? EventDescription { get; set; }
        public DateTime EventDate { get; set; }
        public string? VenueName { get; set; }
        public string? VenueAddress { get; set; }
    }
}
