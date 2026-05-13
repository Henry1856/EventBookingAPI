using FluentValidation;
using Event_Booking_Application.Dto.ResponseDto;
namespace Event_Booking_Application.Validators
{
    public class UpdateEventValidator: AbstractValidator<UpdateEventDto>
    {
        public UpdateEventValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Event Name is required.")
                .MaximumLength(50).WithMessage("Event Name cannot exceed 50 characters.");
            RuleFor(x => x.EventDate)
                .NotEmpty().WithMessage("Event Date is required.")
                .GreaterThan(DateTime.Now).WithMessage("Event Date must be in the future.");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Event Description is required.")
                .MaximumLength(200).WithMessage("Event Description cannot exceed 200 characters.");
            RuleFor(x => x.EventCreatedBy)
                .NotEmpty().WithMessage("Event Created By is required.")
                .MaximumLength(20).WithMessage("Event Created By cannot exceed 20 characters.");
            RuleFor(x => x.Venueid)
                .NotEmpty().WithMessage("Venue ID is required.")
                .GreaterThan(0).WithMessage("Venue ID must be a positive integer.");
            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start Time is required.");
            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End Time is required.")
                .GreaterThan(x => x.StartTime).WithMessage("End Time must be after Start Time.");

        }
    }
}
