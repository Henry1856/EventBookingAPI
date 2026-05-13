using Event_Booking_Application.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace Event_Booking_Application.Dto.RequestDto
{


    public class AddEventDto
    {

        public string Name { get; set; }

        public DateTime EventDate { get; set; }

        public string Description { get; set; }

        public string EventCreatedBy { get; set; }

        public int Venueid { get; set; }

        public TimeSpan StartTime { get; set; }

       
        public TimeSpan EndTime { get; set; }
      //public string? VenueName { get; set; }


    }
}
