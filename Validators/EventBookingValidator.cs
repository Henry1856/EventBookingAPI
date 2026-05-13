using FluentValidation;
using Event_Booking_Application.Dto.RequestDto;
namespace Event_Booking_Application.Validators
{
    public class EventBookingValidator:AbstractValidator<Event_BookingDto>
    {
        public EventBookingValidator()
        {
            RuleFor(x => x.EventId)
                .NotEmpty().WithMessage("Event ID is required.")
                .GreaterThan(0).WithMessage("Event ID must be a positive integer.");
            RuleFor(x => x.userID)
                .NotEmpty().WithMessage("User ID is required.")
                .GreaterThan(0).WithMessage("User ID must be a positive integer.");

        }
    }
}
