namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles
{
    /// <summary>
    /// Define the input of the vehicle.
    /// </summary>
    public class ReturnVehicleInput : IUseCaseInput
    {
        /// <summary>
        /// Gets or sets the vehicle plate.
        /// </summary>
        public string Plate { get; set; } = string.Empty;
    }
}
