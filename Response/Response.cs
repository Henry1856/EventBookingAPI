namespace Event_Booking_Application.Response
{
    public class Response<T>
    {
        public string Message { get; set; }
        public T? Data { get; set; }
        public List<T>? DataList { get; set; }
        public static Response<T> Success(T data, string message = "success")
        {
            return new Response<T>
            {
                Message = message,
                Data = data
            };
        }
        public static Response<T> Error(string message = "Not found")
        {
            return new Response<T>
            {
                Message = message,
                Data = default!
            };
        }
        public static Response<T> Success(List<T >dataList, string message)
        {
            return new Response<T>
            {
                Message = message,
                DataList = dataList,
            };
        }
        //public EventResponse()
        //{
        //}
        //public EventResponse(string message, T data)
        //{
        //    Message = message;
        //    Data = data;
        //}
        //public static EventResponse<T> Success(T data, string message="success")
        //{
        //    return new EventResponse<T>
        //    {
        //        Message= message,
        //        Data= data
        //    };
        //}
        //public static EventResponse<T> NotFound(string message = "Event not found")
        //{
        //    return new EventResponse<T>
        //    {
        //        Message= message,
        //        EventResponseDto= default!
        //    };
        //}
        //public static EventResponse<T> Notavailable(string message = "Bad Request")
        //{
        //    return new EventResponse<T>
        //    {
        //        Message= message,
        //        EventResponseDto= default!
        //    };
        //}
        //public static EventResponse<T> BadRequest(string message = "Bad Request")
        //{
        //    return new EventResponse<T>
        //    {
        //        Message= message,
        //        EventResponseDto= default!
        //    };
        //}
        //public static EventResponse<T> Conflict(string message = "Conflict")
        //{
        //    return new EventResponse<T>
        //    {
        //        Message= message,
        //        EventResponseDto= default!
        //    };
        //}
    }
}
