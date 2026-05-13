using Event_Booking_Application.Response;
using Event_Booking_Application.Data;
using Event_Booking_Application.Dto.RequestDto;
using Event_Booking_Application.Dto.ResponseDto;
using Event_Booking_Application.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
namespace Event_Booking_Application.Services
{
    public class EventService : IEventService
    {
        private readonly ApplicationDbContext dbContext;
        public EventService(ApplicationDbContext applicationDbContext)
        {
            dbContext = applicationDbContext;
        }

        public EventResponse GetAllEvent()
        {
            var allEvents = dbContext.Events
               .Include(e => e.Venue)
               .Select(e => new EventResponseDto
                {
                   EventId = e.EventId,
                   Name = e.Name,
                   EventDate = e.EventDate,
                   Description = e.Description,
                   EventCreatedBy = e.EventCreatedBy,
                   Venueid = e.Venueid,
                   VenueName = e.Venue.Name,
                   StartTime = e.StartTime,
                   EndTime = e.EndTime,
                   Status = e.Status
               })
               .ToList();
            if (allEvents == null)
            {
                return EventResponse.Error("No events found");
            }

            return EventResponse.Success(allEvents, "Event Retrive Successfully");
        }

        public EventResponse GetEventById(int id)
        {
            var fetchedEvent = dbContext.Events
                    .Include(e => e.Venue)
                    .Where(e => e.EventId == id)
                    .Select(e => new EventResponseDto
                    {
                        EventId = e.EventId,
                        Name = e.Name,
                        EventDate = e.EventDate,
                        Description = e.Description,
                        EventCreatedBy = e.EventCreatedBy,
                        Venueid = e.Venueid,
                        VenueName = e.Venue.Name,
                        StartTime = e.StartTime,
                        EndTime = e.EndTime,
                        Status = e.Status
                    })
                    .FirstOrDefault();

            if (fetchedEvent == null)
            {
                return EventResponse.Error("No event found with the given id");
            }

            return EventResponse.Success(fetchedEvent, "Event Retrive Successfully");
            //var eventEntity = dbContext.Events.Find(id);
            //if (eventEntity is null)
            //{
            //    return EventResponse<Event>.NotFound("no event found with the given id");
            //}
            //return EventResponse<Event>.Success(eventEntity, "Event Retrive Successfully");
        }

        public EventResponse CreateEvent(AddEventDto addEventDto)
        {
            var venue = dbContext.Venues.FirstOrDefault(b => b.VenueId == addEventDto.Venueid);
            if (venue == null)
            {

                return EventResponse.Error("venue not found");
            }
            if (!venue.IsVenueAvailable)
            {
                return EventResponse.Error("venue Not Available");
            }

            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            var isConflict = dbContext.Events
                .Any(e =>
                    e.Venueid == addEventDto.Venueid &&
                    e.EventDate.Date == addEventDto.EventDate.Date &&
                    addEventDto.StartTime < e.EndTime &&
                    addEventDto.EndTime > e.StartTime
                );

            if (isConflict)
            {
                return EventResponse.Error("The venue is already booked for the specified date and time.");
            }

            var eventEntity = new Event
            {
                Name = addEventDto.Name,
                EventDate = addEventDto.EventDate,
                Description = addEventDto.Description,
                EventCreatedBy = addEventDto.EventCreatedBy,
                Venueid = addEventDto.Venueid,
                StartTime = addEventDto.StartTime,
                EndTime = addEventDto.EndTime,
                Status = EventStatus.Scheduled,
            };

            dbContext.Events.Add(eventEntity);
            dbContext.SaveChanges();
            var eventHistory = new EventChangeHistory
            {
                EventId = eventEntity.EventId,
                //ChangeDate = DateTime.Now,
                OldDate = eventEntity.EventDate,
                OldName = eventEntity.Name,
                //NewDate = eventEntity.EventDate,
                //NewName = eventEntity.Name,
                //EventChangedBy = addEventDto.EventCreatedBy
            };
            dbContext.EventChangeHistory.Add(eventHistory);
            dbContext.SaveChanges();

            var events = dbContext.Events
                .Include(e => e.Venue)
                .Select(e => new EventResponseDto
                {
                    EventId = e.EventId,
                    Name = e.Name,
                    EventDate = e.EventDate,
                    Description = e.Description,
                    EventCreatedBy = e.EventCreatedBy,
                    Venueid = e.Venueid,
                    VenueName = e.Venue.Name,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    Status = e.Status
                })
                .ToList();
            return EventResponse.Success(events, "Event Created Successfully");
        }
        public EventResponse CancelEvent(int id, EventCancelDto eventCancelDto)
        {
            var existingEvent = dbContext.Events
                 .FirstOrDefault(e => e.EventId == id);
            if (existingEvent == null)
            {
                return EventResponse.Error("No Event Found With Id Entered");
            }
            if (existingEvent.Status == EventStatus.Canceled)
            {
                return EventResponse.Error("Event Already Cancelled");
            }
            existingEvent.Status = EventStatus.Canceled;
            existingEvent.CancelDate = eventCancelDto.CancelDate;
            existingEvent.CancellationReason = eventCancelDto.CancellationReason;
            //var cancelEvent = new CancelEventResponseDto
            //{
            //    EventId = existingEvent.EventId
            //};

            dbContext.Events.Update(existingEvent);
            dbContext.SaveChanges();
            var cancelEvents= new EventResponseDto
            {
                EventId = existingEvent.EventId,
                Name = existingEvent.Name,
                EventDate = existingEvent.EventDate,
                Description = existingEvent.Description,
                EventCreatedBy = existingEvent.EventCreatedBy,
                Venueid = existingEvent.Venueid,
                StartTime = existingEvent.StartTime,
                EndTime = existingEvent.EndTime,
                //Status = existingEvent.Status
            };

            return EventResponse.Success(cancelEvents, "event cancelled successfully");
        }
        public EventResponse CompletedEvent(int id)
        {
            var eventEntity = dbContext.Events
                .FirstOrDefault(e => e.EventId == id);
            if (eventEntity != null)
            {
                return EventResponse.Error("Event not found");
            }
            if (eventEntity.Status== EventStatus.Completed)
            {
                return EventResponse.Error("Event status is COMPLETED already");
            }
            eventEntity.Status = EventStatus.Completed;

            dbContext.Events.Update(eventEntity);
            dbContext.SaveChanges();
            var status = new EventResponseDto
            {
                EventId = eventEntity.EventId,
            };
            return EventResponse.Success(status, "Event successfully commpleted");
        }

        public EventResponse UpdateEvent(int id, AddEventDto eventDto)
        {
            var venue = dbContext.Venues.FirstOrDefault(v => v.VenueId == eventDto.Venueid);
            if (venue == null)
            {
                return EventResponse.Error("venue not found");
            }
            var isCanceledEvent = dbContext.Events
                .Any(e => e.EventId == id && e.Venueid == venue.VenueId && e.Status == EventStatus.Canceled);
            if (isCanceledEvent)
            {
                return EventResponse.Error("cannnot update a canceled event");
            }
            var isCompletedEvent = dbContext.Events
                .Any(e => e.EventId == id && e.Venueid == venue.VenueId && e.Status == EventStatus.Completed);
            if (isCompletedEvent)
            {
                return EventResponse.Error("cannot update a completed event");
            }

            var isConflict = dbContext.Events
                .Any(e =>
                    e.Venueid == eventDto.Venueid &&
                    e.EventDate.Date == eventDto.EventDate.Date &&
                    eventDto.StartTime < e.EndTime &&
                    eventDto.EndTime > e.StartTime
                );
            if (isConflict)
            {
                return EventResponse.Error("The venue is already booked for the specified date and time.");
            }

            var existingEvent = dbContext.Events.FirstOrDefault(e => e.EventId == id);
            if (existingEvent == null)
            {
                return EventResponse.Error("existing Event not found");
            }
            existingEvent.Name = eventDto.Name;
            existingEvent.EventDate = eventDto.EventDate;
            existingEvent.Description = eventDto.Description;
            existingEvent.EventCreatedBy = eventDto.EventCreatedBy;
            existingEvent.Venueid = eventDto.Venueid;
            existingEvent.StartTime = eventDto.StartTime;
            existingEvent.EndTime = eventDto.EndTime;
            dbContext.Events.Update(existingEvent);
            dbContext.SaveChanges();
            var eventHistory = new EventChangeHistory
            {
                EventId = existingEvent.EventId,
                ChangeDate = DateTime.Now,
                NewDate = eventDto.EventDate,
                NewName = eventDto.Name,
                EventChangedBy = eventDto.EventCreatedBy
            };
            dbContext.EventChangeHistory.Add(eventHistory);
            dbContext.SaveChanges();

            var updatedEvent = dbContext.Events
                .Include(e => e.Venue)
                .Where(e => e.EventId == existingEvent.EventId)
                .Select(e => new EventResponseDto
                {
                    EventId = e.EventId,
                    Name = e.Name,
                    EventDate = e.EventDate,
                    Description = e.Description,
                    EventCreatedBy = e.EventCreatedBy,
                    Venueid = e.Venueid,
                    VenueName = e.Venue.Name,
                    StartTime = e.StartTime,
                    EndTime = e.EndTime,
                    Status = e.Status
                })
                .FirstOrDefault();

            return EventResponse.Success(updatedEvent, "Event updated Successfully");
        }

        public EventResponse DeleteEvent(int id)
        {
            var existing = dbContext.Events.FirstOrDefault(e => e.EventId == id);
            if (existing == null)
            {
                return EventResponse.Error("Event not found");
            }
            dbContext.Events.Remove(existing);
            dbContext.SaveChanges();
            var delete = new EventResponseDto
            {
                EventId = id,
            };
            
            return EventResponse.Success(delete, "Event deleted successfully");
        }
    }
}
