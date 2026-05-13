using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Dto.ResponseDto;
using Event_Booking_Application.Models.Entities;
using Event_Booking_Application.Response;

namespace Event_Booking_Application.Services
{
    public interface IEventService
    {
       
        public EventResponse CancelEvent(int id, EventCancelDto eventCancelDto);
        public EventResponse CreateEvent(AddEventDto addEventDto);

        public EventResponse GetAllEvent();
        public EventResponse GetEventById(int id);
        public EventResponse CompletedEvent(int id);
        public EventResponse UpdateEvent(int id, AddEventDto eventDto);
        public EventResponse DeleteEvent(int id);




    }
}