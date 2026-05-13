using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;

namespace GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicles
{
    /// <summary>
    /// Output port for the CreateVehicle use case.
    /// </summary>
    public interface ICreateVehicleOutputPort :
    IOutputPortStandard<CreateVehicleOutput>,
    IOutputPortNotFound
    {
    }
}
