using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Entities;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles
{
    /// <summary>
    /// Use case for creating a vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="RentVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="outputPort">The output port for handling the result of the use case.</param>
    /// <param name="repository">The repository for handling renting operations.</param>
    /// <param name="vehicleRepository">The repository for handling vehicle operations.</param>
    public class RentVehicleUseCase(
       IRentVehicleOutputPort outputPort,
       IRentingRepository repository,
       IVehicleRepository vehicleRepository) : IUseCase<RentVehicleInput>
    {
        private readonly IRentVehicleOutputPort _outputPort = outputPort;
        private readonly IRentingRepository _repository = repository;
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;

        /// <summary>
        /// Is the method that executes the use case for creating a vehicle, it validates the input and returns the output through the output port.
        /// </summary>
        /// <param name="input">The input data for creating a vehicle.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(RentVehicleInput input)
        {
            var userAlreadyHasActiveRental =
        await _repository.HasActiveRentingForCustomerAsync(input?.UserId);

            if (userAlreadyHasActiveRental)
            {
                _outputPort.NotFoundHandle("User already has a rented vehicle.");
                return;
            }

            var vehicle = await _vehicleRepository.GetByPlateAsync(input.Plate);

            if (vehicle is null)
            {
                _outputPort.NotFoundHandle("Vehicle not found.");
                return;
            }

            vehicle.Book();

            var booking = new Renting(vehicle.Id, input.UserId);

            await _vehicleRepository.UpdateAsync(vehicle);
            await _repository.AddAsync(booking);

            _outputPort.StandardHandle(new RentVehicleOutput
            {
                Success = true
            });
        }
    }
}
