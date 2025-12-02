// Validators/CreateLookupRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Validators
{
    public class CreateLookupRequestValidator : AbstractValidator<CreateLookupRequest>
    {
        public CreateLookupRequestValidator()
        {
            RuleFor(x => x.LookupType)
                .NotEmpty().WithMessage("Lookup type is required.")
                .MaximumLength(50).WithMessage("Lookup type cannot exceed 50 characters.");

            RuleFor(x => x.LookupValue)
                .NotEmpty().WithMessage("Lookup value is required.")
                .MaximumLength(100).WithMessage("Lookup value cannot exceed 100 characters.");

            RuleFor(x => x.DisplayOrder)
                .GreaterThan(0).WithMessage("Display order must be greater than 0.");
        }
    }
}