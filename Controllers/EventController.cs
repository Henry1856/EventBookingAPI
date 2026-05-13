using Event_Booking_Application.Data;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Dto.ResponseDto;
using Event_Booking_Application.Models.Entities;
using Event_Booking_Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace Event_Booking_Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IEventService _eventService;

        public EventController(ApplicationDbContext dbContext, IEventService eventService)
        {
            this.dbContext = dbContext;
            _eventService = eventService;
        }

        [HttpGet]
        public ActionResult GetAllEvent()
        {
            var response = _eventService.GetAllEvent();
            return Ok(response);

            //var allEvents = dbContext.Events
            //    .Include(e => e.Venue)
            //    .Select(e => new EventResponseDto
            //    {
            //        EventId = e.EventId,
            //        Name = e.Name,
            //        EventDate = e.EventDate,
            //        Description = e.Description,
            //        EventCreatedBy = e.EventCreatedBy,
            //        Venueid = e.Venueid,
            //        VenueName = e.Venue.Name,
            //        StartTime = e.StartTime,
            //        EndTime = e.EndTime,
            //        Status = e.Status
            //    })
            //    .ToList();
            //return Ok(allEvents);       
        }

        [HttpGet]
        [Route("GetEventById")]
        public IActionResult GetAllEventById(int id)
        {
            var response = _eventService.GetEventById(id);
            return Ok(response);




            //    var fetchedEvent = dbContext.Events
            //        .Include(e => e.Venue)
            //        .Where(e => e.EventId == id)
            //        .Select(e => new EventResponseDto
            //        {
            //            EventId = e.EventId,
            //            Name = e.Name,
            //            EventDate = e.EventDate,
            //            Description = e.Description,
            //            EventCreatedBy = e.EventCreatedBy,
            //            Venueid = e.Venueid,
            //            VenueName = e.Venue.Name,
            //            StartTime = e.StartTime,
            //            EndTime = e.EndTime,
            //            Status = e.Status
            //        })
            //        .FirstOrDefault();

            //    if (fetchedEvent == null)
            //    {
            //        return NotFound();
            //    }

            //    return Ok(fetchedEvent);
        }

        [HttpPost]
        public IActionResult AddEvents([FromBody] AddEventDto addEventDto)
        {

            var response =_eventService.CreateEvent(addEventDto);
            return Ok(response);
            //var response = _eventService.CreateEvent(addEventDto);
            //return Ok(response);


            //var venue = dbContext.Venues.FirstOrDefault(b => b.VenueId == addEventDto.Venueid);
            //if (venue == null)
            //{
            //    return NotFound("venue not found");
            //}
            //if (!venue.IsVenueAvailable)
            //{
            //    return BadRequest("venue is not available");
            //}

            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            //var isConflict = dbContext.Events
            //    .Any(e =>
            //        e.Venueid == addEventDto.Venueid &&
            //        e.EventDate.Date == addEventDto.EventDate.Date &&
            //        addEventDto.StartTime < e.EndTime &&
            //        addEventDto.EndTime > e.StartTime
            //    );

            //if (isConflict)
            //{
            //    return Conflict("The venue is already booked for the specified date and time.");
            //}

            //var eventEntity = new Event
            //{
            //    Name = addEventDto.Name,
            //    EventDate = addEventDto.EventDate,
            //    Description = addEventDto.Description,
            //    EventCreatedBy = addEventDto.EventCreatedBy,
            //    Venueid = addEventDto.Venueid,
            //    StartTime = addEventDto.StartTime,
            //    EndTime = addEventDto.EndTime,
            //    Status = EventStatus.Scheduled,
            //};

            //dbContext.Events.Add(eventEntity);
            //dbContext.SaveChanges();
            //var eventHistory = new EventChangeHistory
            //{
            //    EventId = eventEntity.EventId,
            //    //ChangeDate = DateTime.Now,
            //    OldDate = eventEntity.EventDate,
            //    OldName = eventEntity.Name,
            //    //NewDate = eventEntity.EventDate,
            //    //NewName = eventEntity.Name,
            //    //EventChangedBy = addEventDto.EventCreatedBy
            //};
            //dbContext.EventChangeHistory.Add(eventHistory);
            //dbContext.SaveChanges();

            //var events = dbContext.Events
            //    .Include(e => e.Venue)
            //    .Select(e => new EventResponseDto
            //    {
            //        EventId = e.EventId,
            //        Name = e.Name,
            //        EventDate = e.EventDate,
            //        Description = e.Description,
            //        EventCreatedBy = e.EventCreatedBy,
            //        Venueid = e.Venueid,
            //        VenueName = e.Venue.Name,
            //        StartTime = e.StartTime,
            //        EndTime = e.EndTime,
            //        Status = e.Status
            //    })
            //    .ToList();

            //return Ok(events);
        }

        [HttpPut]
        [Route("cancelEvent")]
        public IActionResult ChangeEventStatus(int id, [FromBody] EventCancelDto eventCancelDto)
        {
            var response = _eventService.CancelEvent(id, eventCancelDto);
            return Ok(response);

            //var existingEvent = dbContext.Events.FirstOrDefault(e => e.EventId == id);
            //if (existingEvent == null)
            //{
            //    return NotFound();
            //}
            //if (existingEvent.Status == EventStatus.Canceled)
            //{
            //    return BadRequest("Event is already canceled");
            //}
            //existingEvent.CancelDate = eventCancelDto.CancelDate;
            //existingEvent.CancellationReason = eventCancelDto.CancellationReason;
            //existingEvent.Status = EventStatus.Canceled;
            //var cancelEvent = new EventCancelDto
            //{
            //    CancelDate = eventCancelDto.CancelDate,
            //    CancellationReason = eventCancelDto.CancellationReason

            //};

            //dbContext.Events.Update(existingEvent);
            //dbContext.SaveChanges();

            //return Ok("Event cancelled successfully");
        }

        [HttpPut]
        [Route("MarkEventAsCompleted")]
        public IActionResult CompletedEvent(int id, [FromBody] EventCompleteDto eventCompleteDto)
        {
            var response = _eventService.CompletedEvent(id);
            return Ok(response);

            //var response = _eventService.CompletedEvent(id);
            //return Ok(response);

            //var completedEvent = dbContext.Events.FirstOrDefault(e => e.EventId == id);
            //if (completedEvent == null)
            //{
            //    return Ok("event not found");
            //}
            //if (completedEvent.Status == EventStatus.Completed)
            //{
            //    return Ok("event already completed");
            //}
            //completedEvent.Status = EventStatus.Completed;
            //dbContext.Events.Update(completedEvent);
            //dbContext.SaveChanges();
            //return Ok("event Completed");
        }

        [HttpPut]
        [Route("UpdateEvent")]
        public IActionResult UpdateEvent(int id, [FromBody] AddEventDto eventDto)
        {

            var response= _eventService.UpdateEvent(id,eventDto);
            return Ok(response);
            //var response = _eventService.UpdateEvent(id, eventDto);
            //return Ok(response);


            //var venue = dbContext.Venues.FirstOrDefault(v => v.VenueId == eventDto.Venueid);
            //if (venue == null)
            //{
            //    return NotFound("venue not found");
            //}
            //var isCanceledEvent = dbContext.Events
            //    .Any(e => e.EventId == id && e.Venueid == venue.VenueId && e.Status == EventStatus.Canceled);
            //if (isCanceledEvent)
            //{
            //    return Ok("cannnot update a canceled event");
            //}
            //var isCompletedEvent = dbContext.Events
            //    .Any(e => e.EventId == id && e.Venueid == venue.VenueId && e.Status == EventStatus.Completed);
            //if (isCompletedEvent)
            //{
            //    return Ok("cannot update a completed event");
            //}

            //var isConflict = dbContext.Events
            //    .Any(e =>
            //        e.Venueid == eventDto.Venueid &&
            //        e.EventDate.Date == eventDto.EventDate.Date &&
            //        eventDto.StartTime < e.EndTime &&
            //        eventDto.EndTime > e.StartTime
            //    );
            //if (isConflict)
            //{
            //    return Conflict("The venue is already booked for the specified date and time.");
            //}

            //var existingEvent = dbContext.Events.FirstOrDefault(e => e.EventId == id);
            //if (existingEvent == null)
            //{
            //    return NotFound();
            //}
            //existingEvent.Name = eventDto.Name;
            //existingEvent.EventDate = eventDto.EventDate;
            //existingEvent.Description = eventDto.Description;
            //existingEvent.EventCreatedBy = eventDto.EventCreatedBy;
            //existingEvent.Venueid = eventDto.Venueid;
            //existingEvent.StartTime = eventDto.StartTime;
            //existingEvent.EndTime = eventDto.EndTime;
            //dbContext.Events.Update(existingEvent);
            //dbContext.SaveChanges();
            //var eventHistory = new EventChangeHistory
            //{
            //    EventId = existingEvent.EventId,
            //    ChangeDate = DateTime.Now,
            //    NewDate = eventDto.EventDate,
            //    NewName = eventDto.Name,
            //    EventChangedBy = eventDto.EventCreatedBy
            //};
            //dbContext.EventChangeHistory.Add(eventHistory);
            //dbContext.SaveChanges();

            //var updatedEvent = dbContext.Events
            //    .Include(e => e.Venue)
            //    .Where(e => e.EventId == existingEvent.EventId)
            //    .Select(e => new EventResponseDto
            //    {
            //        EventId = e.EventId,
            //        Name = e.Name,
            //        EventDate = e.EventDate,
            //        Description = e.Description,
            //        EventCreatedBy = e.EventCreatedBy,
            //        Venueid = e.Venueid,
            //        VenueName = e.Venue.Name,
            //        StartTime = e.StartTime,
            //        EndTime = e.EndTime,
            //        Status = e.Status
            //    })
            //    .FirstOrDefault();

            //return Ok(updatedEvent);
        }

        [HttpDelete]
        [Route("DeleteEvent")]
        public IActionResult DeleteEvent(int id)
        {
            var response =_eventService.DeleteEvent(id);
            return Ok(response);
            //var response = _eventService.DeleteEvent(id);
            //return Ok(response);


            //var existing = dbContext.Events.FirstOrDefault(e => e.EventId == id);
            //if (existing == null)
            //{
            //    return NotFound();
            //}
            //dbContext.Events.Remove(existing);
            //dbContext.SaveChanges();
            //return Ok();
        }
    }
}
