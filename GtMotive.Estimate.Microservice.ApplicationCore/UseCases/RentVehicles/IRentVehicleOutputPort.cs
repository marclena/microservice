namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles
{
    /// <summary>
    /// Output port for the RentVehicle use case.
    /// </summary>
    public interface IRentVehicleOutputPort :
    IOutputPortStandard<RentVehicleOutput>,
    IOutputPortNotFound
    {
    }
}
