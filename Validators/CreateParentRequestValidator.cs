// Validators/CreateParentRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;

namespace StudentManagementAPI.Validators
{
    public class CreateParentRequestValidator : AbstractValidator<CreateParentRequest>
    {
        public CreateParentRequestValidator()
        {
            RuleFor(x => x.ParentType)
                .NotEmpty().WithMessage("Parent type is required.")
                .Must(pt => new[] { "Father", "Mother" }.Contains(pt))
                .WithMessage("Parent type must be Father or Mother.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Parent full name is required.")
                .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.")
                .Matches("^[a-zA-Z ]+$").WithMessage("Full name can only contain letters and spaces.");

            RuleFor(x => x.MobileNumber)
                .Matches(@"^[0-9]{10}$").WithMessage("Mobile number must be 10 digits.")
                .MaximumLength(15).WithMessage("Mobile number cannot exceed 15 characters.")
                .When(x => !string.IsNullOrEmpty(x.MobileNumber));

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Valid email address is required.")
                .MaximumLength(100).WithMessage("Email cannot exceed 100 characters.")
                .When(x => !string.IsNullOrEmpty(x.Email));
        }
    }
}