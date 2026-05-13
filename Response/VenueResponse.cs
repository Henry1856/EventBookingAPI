namespace Event_Booking_Application.Response
{
    public class VenueResponse <T>
    {
        public string Message { get; set; }
        public T VenueResponseDto { get; set; }
        public VenueResponse()
        {
        }
        public VenueResponse(string message, T venueResponseDto)
        {
            Message = message;
            VenueResponseDto = venueResponseDto;
        }
        public static VenueResponse<T> Success(T venueResponseDto, string message="success")
        {
            return new VenueResponse<T>
            {
                Message= message,
                VenueResponseDto= venueResponseDto
            };
        }
        public static VenueResponse<T> NotFound(string message = "Venue not found")
        {
            return new VenueResponse<T>
            {
                Message= message,
                VenueResponseDto= default!
            };
        }
    }
}
