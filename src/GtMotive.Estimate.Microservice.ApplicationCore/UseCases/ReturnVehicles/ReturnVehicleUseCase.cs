using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles
{
    /// <summary>
    /// Use case for returning   a vehicle.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ReturnVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="outputPort">The output port for handling the result of the use case.</param>
    /// <param name="vehicleRepository">The repository for handling vehicle operations.</param>
    /// <param name="rentingRepository">The repository for handling renting operations.</param>
    public class ReturnVehicleUseCase(
        IReturnVehicleOutputPort outputPort,
        IVehicleRepository vehicleRepository,
        IRentingRepository rentingRepository) : IUseCase<ReturnVehicleInput>
    {
        private readonly IVehicleRepository _vehicleRepository = vehicleRepository;
        private readonly IRentingRepository _rentingRepository = rentingRepository;
        private readonly IReturnVehicleOutputPort _outputPort = outputPort;

        /// <summary>
        /// Is the method that executes the use case for creating a vehicle, it validates the input and returns the output through the output port.
        /// </summary>
        /// <param name="input">The input data for returning a vehicle.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(ReturnVehicleInput input)
        {
            var vehicle = await _vehicleRepository.GetByPlateAsync(input?.Plate);

            if (vehicle is null)
            {
                _outputPort.NotFoundHandle("Vehicle not found.");
                return;
            }

            var renting = await _rentingRepository.GetActiveByVehicleIdAsync(vehicle.Id);

            if (renting is null)
            {
                _outputPort.NotFoundHandle("No active renting found for this vehicle.");
                return;
            }

            renting.Return();
            vehicle.Return();
            await _rentingRepository.UpdateAsync(renting);
            await _vehicleRepository.UpdateAsync(vehicle);

            _outputPort.StandardHandle(new ReturnVehicleOutput
            {
                Success = true
            });
        }
    }
}
