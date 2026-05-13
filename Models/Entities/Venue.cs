namespace Event_Booking_Application.Models.Entities
{
    public class Venue
    {
        public int VenueId { get; set; }
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required int Capacity { get; set; }
        public bool IsVenueAvailable { get; set; }
        public List<Event> Events { get; set; } = new();
    }
}
