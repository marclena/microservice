using System.Collections.Generic;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ListVehicles
{
    /// <summary>
    /// Output of the list vehicle use case.
    /// </summary>
    public class ListVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets or sets the list of vehicles.
        /// </summary>
        public IReadOnlyCollection<VehicleDto> Vehicles { get; set; }
    }
}
