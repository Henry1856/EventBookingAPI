namespace Event_Booking_Application.Dto.ResponseDto
{
    public class UpdateEventDto
    {
        public string Name { get; set; }

        public DateTime EventDate { get; set; }

        public string Description { get; set; }

        public string EventCreatedBy { get; set; }

        public int Venueid { get; set; }

        public TimeSpan StartTime { get; set; }


        public TimeSpan EndTime { get; set; }
    }
}
