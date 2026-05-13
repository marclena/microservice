namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles
{
    /// <summary>
    /// Output of the return vehicle use case.
    /// </summary>
    public class ReturnVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets or sets a value indicating whether the vehicle was returned successfully.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the error message if the vehicle return failed.
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}
