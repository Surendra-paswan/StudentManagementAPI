// Validators/CreateBiometricRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;

namespace StudentManagementAPI.Validators
{
    public class CreateBiometricRequestValidator : AbstractValidator<CreateBiometricRequest>
    {
        public CreateBiometricRequestValidator()
        {
            RuleFor(x => x.Gender)
                .NotEmpty().WithMessage("Gender is required.")
                .Must(g => new[] { "Male", "Female", "Other" }.Contains(g))
                .WithMessage("Gender must be Male, Female, or Other.");

            RuleFor(x => x.BloodGroup)
                .Must(bg => bg == null || new[] { "A+", "A-", "B+", "B-", "O+", "O-", "AB+", "AB-" }.Contains(bg))
                .WithMessage("Invalid blood group.");

            RuleFor(x => x.MaritalStatus)
                .Must(ms => ms == null || new[] { "Single", "Married", "Divorced" }.Contains(ms))
                .WithMessage("Marital status must be Single, Married, or Divorced.");
        }
    }
}