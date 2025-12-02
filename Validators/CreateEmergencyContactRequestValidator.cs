// Validators/CreateEmergencyContactRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;

namespace StudentManagementAPI.Validators
{
    public class CreateEmergencyContactRequestValidator : AbstractValidator<CreateEmergencyContactRequest>
    {
        public CreateEmergencyContactRequestValidator()
        {
            RuleFor(x => x.ContactName)
                .NotEmpty().WithMessage("Emergency contact name is required.")
                .MaximumLength(100).WithMessage("Contact name cannot exceed 100 characters.")
                .Matches("^[a-zA-Z ]+$").WithMessage("Contact name can only contain letters and spaces.");

            RuleFor(x => x.Relation)
                .NotEmpty().WithMessage("Relation is required.")
                .MaximumLength(50).WithMessage("Relation cannot exceed 50 characters.");

            RuleFor(x => x.ContactNumber)
                .NotEmpty().WithMessage("Contact number is required.")
                .Matches(@"^[0-9]{10}$").WithMessage("Contact number must be 10 digits.")
                .MaximumLength(15).WithMessage("Contact number cannot exceed 15 characters.");
        }
    }
}