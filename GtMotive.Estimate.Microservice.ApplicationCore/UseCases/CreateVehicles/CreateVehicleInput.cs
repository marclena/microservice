using System;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>
    /// Define the input of the vehicle.
    /// </summary>
    public class CreateVehicleInput : IUseCaseInput
    {
        /// <summary>
        /// Gets or sets the person identification.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the person name.
        /// </summary>
        public string Model { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the vehicle plate.
        /// </summary>
        public string Plate { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the manufactured date of the vehicle.
        /// </summary>
        public DateTime ManufacturedDate { get; set; }
    }
}
