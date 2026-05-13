using Event_Booking_Application.Models.Entities;

namespace Event_Booking_Application.Dto.ResponseDto
{
    public class EventResponseDto
    {
        public int EventId { get; set; }
        public string Name { get; set; }
        public DateTime EventDate { get; set; }
        public string Description { get; set; }
        public string EventCreatedBy { get; set; }
        public int Venueid { get; set; }
        public string VenueName { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        //public Venue Venue { get; set; }
        public EventStatus Status { get; set; }
    }
}
