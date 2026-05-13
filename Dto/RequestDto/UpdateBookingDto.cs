namespace Event_Booking_Application.Dto.RequestDto
{
    public class UpdateBookingDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }

        public required string  PhoneNumber { get; set; }
    }
}
