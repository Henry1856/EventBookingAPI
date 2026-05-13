using FluentValidation;
using Event_Booking_Application.Dto.RequestDto;
namespace Event_Booking_Application.Validators
{
    public class UpdateVenueValidator:AbstractValidator<UpdateVenueDto>
    {
        public UpdateVenueValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Venue Name is required.")
                .MaximumLength(100).WithMessage("Venue Name cannot exceed 100 characters.");
            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Venue Address is required.")
                .MaximumLength(200).WithMessage("Venue Address cannot exceed 200 characters.");
            RuleFor(x => x.Capacity)
                .NotEmpty().WithMessage("Venue Capacity is required.")
                .GreaterThan(0).WithMessage("Venue Capacity must be a positive integer.");
        }
    }
}
