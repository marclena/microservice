using System;
using FluentValidation;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.Validator
{
    /// <summary>
    /// Validator for the input of the RentVehicleUseCase.
    /// </summary>
    public class CreateVehicleInputValidator : AbstractValidator<CreateVehicleInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVehicleInputValidator"/> class.
        /// </summary>
        public CreateVehicleInputValidator()
        {
            RuleFor(x => x.Model)
                .NotEmpty();

            RuleFor(x => x.Plate)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty();

            RuleFor(x => x.ManufacturedDate)
          .Must(date => date >= DateTime.UtcNow.AddYears(-5))
          .WithMessage("Vehicle cannot be older than 5 years");
        }
    }
}
