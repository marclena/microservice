namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles
{
    /// <summary>
    /// Output port for the ReturnVehicle use case.
    /// </summary>
    public interface IReturnVehicleOutputPort :
    IOutputPortStandard<ReturnVehicleOutput>,
    IOutputPortNotFound
    {
    }
}
