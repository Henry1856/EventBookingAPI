namespace Event_Booking_Application.Dto.RequestDto
{
    public class AddVenueDto
    {
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required int Capacity { get; set; }
        public bool IsVenueAvailable { get; set; }

    }
}
