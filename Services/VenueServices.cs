using Event_Booking_Application.Data;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Dto.ResponseDto;
using Event_Booking_Application.Models.Entities;
using Event_Booking_Application.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Event_Booking_Application.Services
{
    public class VenueServices : IVenueServices
    {
        private readonly ApplicationDbContext dbContext;
        public VenueServices(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public  Response<VenueResponseDto> GetAllVenues()
        {
            var venues = dbContext.Venues
                .Include(v => v.Events)
                .ToList();

            var venueList = venues.Select(v => new VenueResponseDto
            {
                Name = v.Name,
                Address = v.Address,
                Capacity = v.Capacity,
                IsVenueAvailable = v.IsVenueAvailable,
                EventName = v.Events.FirstOrDefault() != null ? v.Events.FirstOrDefault()!.Name : null
            }).ToList();

            return Response<VenueResponseDto>.Success(venueList, "Venues retrieved successfully");
        }
        public VenueResponse<Venue> GetVenueById(int id)
        {
            var venue = dbContext.Venues.Find(id);
            if (venue is null)
            {
                return VenueResponse<Venue>.NotFound("no venue found with the given id");
            }
            return VenueResponse<Venue>.Success(venue);
        }
        public Venue CreateVenue(AddVenueDto addVenueDto)
        {
            var venueEntity = new Venue()
            {
                Address = addVenueDto.Address,
                Capacity = addVenueDto.Capacity,
                Name = addVenueDto.Name,
                IsVenueAvailable = true
            };
            dbContext.Venues.Add(venueEntity);
            dbContext.SaveChanges();
            return venueEntity;
        }
        public VenueResponse<Venue> UpdateVenue(int id, UpdateVenueDto updateVenueDto)
        {
            var existingVenue = dbContext.Venues.Find(id);
            if (existingVenue is null)
            {
                return VenueResponse<Venue>.NotFound("no venue found with the given id");
            }
            existingVenue.Name = updateVenueDto.Name;
            existingVenue.Address = updateVenueDto.Address;
            existingVenue.Capacity = updateVenueDto.Capacity;
            dbContext.Venues.Update(existingVenue);
            dbContext.SaveChanges();
            return VenueResponse<Venue>.Success(existingVenue, "Venue updated successfully");
        }
        public VenueResponse<Venue> DeleteVenue(int id)
        {
            var existingVenue = dbContext.Venues.Find(id);
            if (existingVenue is null)
            {
                return VenueResponse<Venue>.NotFound("No Venue Found With The Given Id");
            }
            dbContext.Venues.Remove(existingVenue);
            dbContext.SaveChanges();
            return VenueResponse<Venue>.Success(existingVenue, "venue deleted successfully");
        }

    }
}
