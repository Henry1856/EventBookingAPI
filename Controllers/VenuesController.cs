using Event_Booking_Application.Data;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Models.Entities;
using Event_Booking_Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Event_Booking_Application.Controllers
{
    //[Authorize(Policy = "AdminOnly")]
    [Route("api/[controller]")]
    [ApiController]
    public class VenuesController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IVenueServices _venueServices;

        public VenuesController(ApplicationDbContext dbContext, IVenueServices venueServices)
        {
            _dbContext=dbContext;
            _venueServices = venueServices;
        }
        [HttpGet]
        public IActionResult GetAllVenues()
        {
            var allVenues = _venueServices.GetAllVenues();
            return Ok(allVenues);
        }
        [HttpGet]
        [Route("id")]
        public IActionResult GetVenueById(int id)
        {

            var venue = _venueServices.GetVenueById(id);
            return Ok(venue);
        }
        [HttpPost]
        public IActionResult AddVenue(AddVenueDto addVenueDto)
        {
            var createVenue = _venueServices.CreateVenue(addVenueDto);
            return Ok(createVenue);
        }
        [HttpPut]
        [Route("Update")]
        public IActionResult UpdateVenue(int id, UpdateVenueDto updateVenueDto)
        {
             var updateVenue = _venueServices.UpdateVenue(id, updateVenueDto);
           
            return Ok(updateVenue);
        }
        [HttpDelete]
        [Route("Delete")]
        public IActionResult DeleteVenue(int id)
        {
            var deleteVenue = _venueServices.DeleteVenue(id);
           
            return Ok(deleteVenue);
        }
        //[HttpGet]

        //public IActionResult GetAllVenues()
        //{
        //   var allVenues= dbContext.Venues.ToList();
        //    return Ok(allVenues);
        //}

        //[HttpGet]
        //[Route("{VenueId:int}")]
        //public IActionResult GetVenueById(int id)
        //{
        //    var vanue = dbContext.Venues.Find(id);
        //    {
        //        if (vanue is null)
        //        {
        //            return NotFound();
        //        }
        //    }
        //    return Ok(vanue);

        //}
        //[HttpPost]
        //public IActionResult AddVenue(AddVenueDto addVenueDto)
        //{
        //    var venueEntity = new Venue()
        //    { Address = addVenueDto.Address,
        //      Capacity = addVenueDto.Capacity,
        //      Name = addVenueDto.Name,
        //      IsVenueAvailable= true
        //    };

        //    dbContext.Venues.Add(venueEntity);
        //    dbContext.SaveChanges();
        //    return Ok(venueEntity);
        //}
        //[HttpPut]
        //[Route("{VenueId:int}")]
        //public IActionResult UpdateVenue(int id,UpdateVenueDto updateVenueDto)
        //{
        //    var existingVenue = dbContext.Venues.Find(id);
        //    if (existingVenue is null)
        //    {
        //        return NotFound();
        //    }
        //    existingVenue.Name = updateVenueDto.Name;
        //    existingVenue.Address = updateVenueDto.Address;
        //    existingVenue.Capacity = updateVenueDto.Capacity;
        //    //existingVenue.IsVenueAvailable = true;
        //    dbContext.Venues.Update(existingVenue);
        //    dbContext.SaveChanges();
        //    return Ok(existingVenue);
        //}
        //[HttpDelete]
        //[Route("{VenueId:int}")]
        //public IActionResult DeleteVenue(int id)
        //{
        //    var existingVenue = dbContext.Venues.Find(id);
        //    if (existingVenue is null)
        //    {
        //        return NotFound();
        //    }
        //    dbContext.Venues.Remove(existingVenue);
        //    dbContext.SaveChanges();
        //    return Ok(existingVenue);
        //}

    }
}
