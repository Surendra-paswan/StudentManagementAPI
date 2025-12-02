// Validators/CreateAcademicQualificationRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;

namespace StudentManagementAPI.Validators
{
    public class CreateAcademicQualificationRequestValidator : AbstractValidator<CreateAcademicQualificationRequest>
    {
        public CreateAcademicQualificationRequestValidator()
        {
            RuleFor(x => x.Qualification)
                .NotEmpty().WithMessage("Qualification is required.")
                .MaximumLength(100).WithMessage("Qualification cannot exceed 100 characters.");

            RuleFor(x => x.BoardUniversity)
                .NotEmpty().WithMessage("Board/University is required.")
                .MaximumLength(100).WithMessage("Board/University cannot exceed 100 characters.");

            RuleFor(x => x.InstitutionName)
                .NotEmpty().WithMessage("Institution name is required.")
                .MaximumLength(200).WithMessage("Institution name cannot exceed 200 characters.");

            RuleFor(x => x.PassedYear)
                .InclusiveBetween(1900, DateTime.Now.Year).WithMessage($"Passed year must be between 1900 and {DateTime.Now.Year}.");

            RuleFor(x => x.DivisionGPA)
                .MaximumLength(20).WithMessage("Division/GPA cannot exceed 20 characters.");
        }
    }
}