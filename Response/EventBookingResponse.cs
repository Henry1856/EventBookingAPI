using Event_Booking_Application.Dto.REsponseDto;

namespace Event_Booking_Application.Response
{
    public class EventBookingResponse
    {
        public required string Message {  get; set; }
        public EventBookingResponseDto? Data { get; set; }
        public List<EventBookingResponseDto> Lists { get; set; }



        public static EventBookingResponse Success(EventBookingResponseDto? data, string message)
        {
            return new EventBookingResponse
            {
                Message = message,
                Data = data,
            };
        }
        public static EventBookingResponse Error(string message)
        {
            return new EventBookingResponse
            { 
                Message = message 
            };
        }
        public static EventBookingResponse Success(List<EventBookingResponseDto>? data, string message)
        {
            return new EventBookingResponse
            {
                Message = message,
                Lists=data
            };
        }
    }
}
