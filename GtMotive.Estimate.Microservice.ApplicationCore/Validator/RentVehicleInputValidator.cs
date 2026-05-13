using FluentValidation;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.Validator
{
    /// <summary>
    /// Validator for the input of the RentVehicleUseCase.
    /// </summary>
    public class RentVehicleInputValidator : AbstractValidator<RentVehicleInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RentVehicleInputValidator"/> class.
        /// </summary>
        public RentVehicleInputValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty();

            RuleFor(x => x.Plate)
                .NotEmpty();
        }
    }
}
