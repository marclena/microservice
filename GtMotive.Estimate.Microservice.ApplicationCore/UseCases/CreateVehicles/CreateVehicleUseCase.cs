using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicles;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>
    /// Use case for creating a vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="CreateVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="outputPort">The output port for handling the result of the use case.</param>
    /// <param name="validator">The validator for validating the input of the use case.</param>
    /// <param name="repository">The repository for managing vehicle data.</param>
    public class CreateVehicleUseCase(
        ICreateVehicleOutputPort outputPort,
        IValidator<CreateVehicleInput> validator,
        IVehicleRepository repository) : IUseCase<CreateVehicleInput>
    {
        private readonly ICreateVehicleOutputPort _outputPort = outputPort;
        private readonly IValidator<CreateVehicleInput> _validator = validator;
        private readonly IVehicleRepository _repository = repository;

        /// <summary>
        /// Is the method that executes the use case for creating a vehicle, it validates the input and returns the output through the output port.
        /// </summary>
        /// <param name="input">The input data for creating a vehicle.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(CreateVehicleInput input)
        {
            var validationResult = await _validator.ValidateAsync(input);

            if (!validationResult.IsValid)
            {
                var error = validationResult.Errors?.FirstOrDefault()?.ErrorMessage;

                _outputPort.NotFoundHandle(error); // ideally this should be a validation port
                return;
            }

            var vehicle = new Vehicle(input?.Name, input?.Model, input?.Plate, input.ManufacturedDate);

            // call repository
            await _repository.AddAsync(vehicle);

            _outputPort.StandardHandle(new CreateVehicleOutput
            {
                Success = true
            });
        }
    }
}
