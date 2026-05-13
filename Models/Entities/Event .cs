namespace Event_Booking_Application.Models.Entities
{
    public class Event
    {
        public int EventId { get; set; }
        public string EventCreatedBy { get; set; }
        public string? Name { get; set; }
        public DateTime EventDate { get; set; }
        public required string Description { get; set; }
        public int Venueid { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public Venue Venue { get; set; }
        public EventStatus Status { get; set; }
        public DateTime? CancelDate { get; set; }

        public string? CancellationReason { get; set; }

        public List<Event_Booking>Event_Bookings {  get; set; }
    }
    public class EventChangeHistory
    {
        public int EventChangeHistoryId { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public DateTime? ChangeDate { get; set; }
        public DateTime? OldDate { get; set; }
        public string? OldName { get; set; }
        public DateTime? NewDate { get; set; }
        public string? NewName { get; set; }
        public  string? EventChangedBy { get; set; }

    }



    public class CancelEvent
    {       
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public DateTime CancelDate { get; set; }
        public required string CanceledBy { get; set; }
        public required string CancellationReason { get; set; }
    }

    public enum EventStatus
    {
        Scheduled,
        Canceled,
        Completed
    }
}
