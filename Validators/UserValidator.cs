using Event_Booking_Application.Dto.RequestDto;
using FluentValidation;
namespace Event_Booking_Application.Validators;

public class UserValidator: AbstractValidator<AddUsersDto>
{
    public UserValidator()
    {
        RuleFor(x=>x.FirstName)
            .NotEmpty().WithMessage("First Name is required.")
            .MaximumLength(50).WithMessage("First Name cannot exceed 50 characters.");
        RuleFor(x=>x.LastName)
            .NotEmpty().WithMessage("Last Name is required.")
            .MaximumLength(50).WithMessage("Last Name cannot exceed 50 characters.");
        RuleFor(x=>x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.");
        RuleFor(x=>x.PhoneNumber)
            .NotEmpty().WithMessage("Phone Number is required.")
            .Matches(@"^(\+234|0)(7|8|9)(0|1)\d{8}$").WithMessage("Invalid phone number format.");
    }
}
 