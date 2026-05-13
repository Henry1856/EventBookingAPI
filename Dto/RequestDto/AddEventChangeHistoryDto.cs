using Event_Booking_Application.Models.Entities;

namespace Event_Booking_Application.Dto.RequestDto
{
    public class AddEventChangeHistoryDto
    {
        public required int EventId { get; set; }
        public int EventChangeHistoryId { get; set; }
        
        public DateTime ChangeDate { get; set; }
        public DateTime? OldDate { get; set; }
        public string? OldName { get; set; }
        public DateTime? NewDate { get; set; }
        public string? NewName { get; set; }
        public  string? EventChangedBy { get; set; }
        
    }
}
