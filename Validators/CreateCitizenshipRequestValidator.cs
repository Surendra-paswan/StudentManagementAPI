// Validators/CreateCitizenshipRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;

namespace StudentManagementAPI.Validators
{
    public class CreateCitizenshipRequestValidator : AbstractValidator<CreateCitizenshipRequest>
    {
        public CreateCitizenshipRequestValidator()
        {
            RuleFor(x => x.CitizenshipNumber)
                .NotEmpty().WithMessage("Citizenship number is required.")
                .MaximumLength(20).WithMessage("Citizenship number cannot exceed 20 characters.")
                .Matches("^[0-9]+$").WithMessage("Citizenship number must contain only numbers.");

            RuleFor(x => x.Nationality)
                .NotEmpty().WithMessage("Nationality is required.")
                .MaximumLength(50).WithMessage("Nationality cannot exceed 50 characters.");

            RuleFor(x => x.IssueDate)
                .NotEmpty().WithMessage("Issue date is required.")
                .LessThan(DateTime.Now).WithMessage("Issue date cannot be in the future.");

            RuleFor(x => x.IssueDistrict)
                .NotEmpty().WithMessage("Issue district is required.")
                .MaximumLength(50).WithMessage("Issue district cannot exceed 50 characters.");
        }
    }
}