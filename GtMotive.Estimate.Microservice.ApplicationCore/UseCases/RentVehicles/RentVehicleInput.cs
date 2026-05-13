namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles
{
    /// <summary>
    /// Define the input of the vehicle.
    /// </summary>
    public class RentVehicleInput : IUseCaseInput
    {
        /// <summary>
        /// Gets or sets the person identification.
        /// </summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the vehicle plate.
        /// </summary>
        public string Plate { get; set; } = string.Empty;
    }
}
