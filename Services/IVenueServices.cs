using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Dto.ResponseDto;
using Event_Booking_Application.Models.Entities;
using Event_Booking_Application.Response;

namespace Event_Booking_Application.Services
{
    public interface IVenueServices
    {
        Venue CreateVenue(AddVenueDto addVenueDto);
        //Venue? DeleteVenue(int id);
        public VenueResponse<Venue> DeleteVenue(int id);

        //public List<VenueResponseDto> GetAllVenues();
        //public VenueResponse<List<Venue>> GetAllVenues();
        public Response<VenueResponseDto> GetAllVenues();


        //List<Venue> GetAllVenues();
        //Venue? GetVenueById(int id);
        public VenueResponse<Venue> GetVenueById(int id);

        //Venue? UpdateVenue(int id, UpdateVenueDto updateVenueDto);
        public VenueResponse<Venue> UpdateVenue(int id, UpdateVenueDto updateVenueDto);

    }
}