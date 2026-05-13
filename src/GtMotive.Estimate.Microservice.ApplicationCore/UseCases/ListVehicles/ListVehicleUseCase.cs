using System.Linq;
using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Domain.Interfaces;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ListVehicles
{
    /// <summary>
    /// Use case for listing vehicles.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ListVehicleUseCase"/> class.
    /// </remarks>
    /// <param name="outputPort">The output port for handling the result of the use case.</param>
    /// <param name="repository">The repository for accessing vehicle data.</param>
    public class ListVehicleUseCase(
        IListVehicleOutputPort outputPort,
        IVehicleRepository repository) : IUseCase<ListVehicleInput>
    {
        private readonly IListVehicleOutputPort _outputPort = outputPort;
        private readonly IVehicleRepository _repository = repository;

        /// <summary>
        /// Is the method that executes the use case for listing vehicles, it retrieves the data from the repository and returns the output through the output port.
        /// </summary>
        /// <param name="input">The input data for listing vehicles.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task Execute(ListVehicleInput input)
        {
            var vehicles = await _repository.ListAsync();

            var result = vehicles.Select(v => new VehicleDto
            {
                Id = v.Id,
                Plate = v.Plate,
                Name = v.Name
            }).ToList();

            _outputPort.StandardHandle(new ListVehicleOutput
            {
                Vehicles = result
            });
            await Task.CompletedTask;
        }
    }
}
