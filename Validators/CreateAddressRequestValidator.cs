// Validators/CreateAddressRequestValidator.cs
using FluentValidation;
using StudentManagementAPI.DTOs.Requests;

namespace StudentManagementAPI.Validators
{
    public class CreateAddressRequestValidator : AbstractValidator<CreateAddressRequest>
    {
        public CreateAddressRequestValidator()
        {
            RuleFor(x => x.AddressType)
                .NotEmpty().WithMessage("Address type is required.")
                .Must(at => new[] { "Permanent", "Temporary" }.Contains(at))
                .WithMessage("Address type must be Permanent or Temporary.");

            RuleFor(x => x.Province)
                .NotEmpty().WithMessage("Province is required.")
                .MaximumLength(50).WithMessage("Province cannot exceed 50 characters.");

            RuleFor(x => x.District)
                .NotEmpty().WithMessage("District is required.")
                .MaximumLength(50).WithMessage("District cannot exceed 50 characters.");

            RuleFor(x => x.Municipality)
                .NotEmpty().WithMessage("Municipality is required.")
                .MaximumLength(100).WithMessage("Municipality cannot exceed 100 characters.");

            RuleFor(x => x.WardNumber)
                .InclusiveBetween(1, 35).WithMessage("Ward number must be between 1 and 35.");

            RuleFor(x => x.ToleStreet)
                .MaximumLength(200).WithMessage("Tole/Street cannot exceed 200 characters.");

            RuleFor(x => x.HouseNumber)
                .MaximumLength(50).WithMessage("House number cannot exceed 50 characters.");
        }
    }
}