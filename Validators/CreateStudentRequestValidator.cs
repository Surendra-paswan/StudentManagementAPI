// Validators/CreateStudentRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;

namespace StudentManagementAPI.Validators
{
    public class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
    {
        public CreateStudentRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name cannot exceed 50 characters.")
                .Matches("^[a-zA-Z ]+$").WithMessage("First name can only contain letters and spaces.");

            RuleFor(x => x.MiddleName)
                .MaximumLength(50).WithMessage("Middle name cannot exceed 50 characters.")
                .Matches("^[a-zA-Z ]*$").WithMessage("Middle name can only contain letters and spaces.")
                .When(x => !string.IsNullOrEmpty(x.MiddleName));

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name cannot exceed 50 characters.")
                .Matches("^[a-zA-Z ]+$").WithMessage("Last name can only contain letters and spaces.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Date of birth is required.")
                .LessThan(DateTime.Now.AddYears(-16)).WithMessage("Student must be at least 16 years old.")
                .GreaterThan(DateTime.Now.AddYears(-60)).WithMessage("Student cannot be older than 60 years.");

            RuleFor(x => x.PlaceOfBirth)
                .NotEmpty().WithMessage("Place of birth is required.")
                .MaximumLength(100).WithMessage("Place of birth cannot exceed 100 characters.");

            // Nested validators
            RuleFor(x => x.Citizenship).NotNull().WithMessage("Citizenship information is required.");
            RuleFor(x => x.Contacts).NotNull().WithMessage("Contact information is required.");
            RuleFor(x => x.Biometrics).NotNull().WithMessage("Biometric information is required.");

            RuleForEach(x => x.Addresses).SetValidator(new CreateAddressRequestValidator());
            RuleForEach(x => x.EmergencyContacts).SetValidator(new CreateEmergencyContactRequestValidator());
            RuleForEach(x => x.Parents).SetValidator(new CreateParentRequestValidator());
            RuleForEach(x => x.AcademicQualifications).SetValidator(new CreateAcademicQualificationRequestValidator());
        }
    }
}