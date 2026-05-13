namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ListVehicles
{
    /// <summary>
    /// Output port for the ListVehicle use case.
    /// </summary>
    public interface IListVehicleOutputPort :
    IOutputPortStandard<ListVehicleOutput>,
    IOutputPortNotFound
    {
    }
}
