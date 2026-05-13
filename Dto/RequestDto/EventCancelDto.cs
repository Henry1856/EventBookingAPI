namespace Event_Booking_Application.Dto.RequestDto
{
    public class EventCancelDto
    {
        public DateTime CancelDate { get; set; }
        public required string CancellationReason { get; set; }
        //public string Status { get; set; }

    }
}
