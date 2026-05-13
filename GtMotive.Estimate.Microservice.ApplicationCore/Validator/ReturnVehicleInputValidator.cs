using FluentValidation;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.Validator
{
    /// <summary>
    /// Validator for the input of the RentVehicleUseCase.
    /// </summary>
    public class ReturnVehicleInputValidator : AbstractValidator<ReturnVehicleInput>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReturnVehicleInputValidator"/> class.
        /// </summary>
        public ReturnVehicleInputValidator()
        {
            RuleFor(x => x.Plate)
                .NotEmpty();
        }
    }
}
