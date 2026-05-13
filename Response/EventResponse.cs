using Event_Booking_Application.Dto.ResponseDto;

namespace Event_Booking_Application.Response
{
    public class EventResponse 
    {
        public string Message { get; set; }
        public EventResponseDto? Data { get; set; }
        public List<EventResponseDto>? DataList { get; set; }
        public  static EventResponse Success(EventResponseDto data, string message = "success")
        {
            return new EventResponse
            {
                Message = message,
                Data = data,

            };
        }
        public static EventResponse Success(List<EventResponseDto>? dataList, string message = "success")
        {
            return new EventResponse
            {
                Message = message,
                DataList = dataList,
            };
        }
        public static EventResponse Error(string message = "Event not found")
        {
            return new EventResponse
            {
                Message = message,
                Data = null!
            };
        }

    }
}
