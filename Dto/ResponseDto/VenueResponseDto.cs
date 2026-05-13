namespace Event_Booking_Application.Dto.ResponseDto
{
    public class VenueResponseDto
    {
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required int Capacity { get; set; }
        public bool IsVenueAvailable { get; set; }
        public string? EventName { get; set; }

    }
}
