namespace Event_Booking_Application.Dto.RequestDto
{
    public class UpdateVenueDto
    {
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required int Capacity { get; set; }
    }
}
