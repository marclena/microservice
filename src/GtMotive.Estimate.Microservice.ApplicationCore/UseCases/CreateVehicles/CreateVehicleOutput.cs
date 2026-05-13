namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles
{
    /// <summary>
    /// Output of the create vehicle use case.
    /// </summary>
    public class CreateVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets or sets a value indicating whether the vehicle was created successfully.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the error message if the vehicle creation failed.
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}
