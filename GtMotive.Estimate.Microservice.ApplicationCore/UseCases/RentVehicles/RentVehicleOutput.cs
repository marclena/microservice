namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles
{
    /// <summary>
    /// Output of the rent vehicle use case.
    /// </summary>
    public class RentVehicleOutput : IUseCaseOutput
    {
        /// <summary>
        /// Gets or sets a value indicating whether the vehicle was rented successfully.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the error message if the vehicle rental failed.
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}
