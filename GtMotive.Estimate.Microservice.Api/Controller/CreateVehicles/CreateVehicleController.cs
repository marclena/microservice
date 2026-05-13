using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controller.CreateVehicles
{
    [ApiController]
    [Route("api/vehicles")]
    public class CreateVehicleController(
        IUseCase<CreateVehicleInput> useCase,
        CreateVehiclePresenter presenter) : ControllerBase
    {
        private readonly IUseCase<CreateVehicleInput> _useCase = useCase;
        private readonly CreateVehiclePresenter _presenter = presenter;

        /// <summary>
        /// Create a new vehicle with the provided details. The input should include the vehicle's name, model, plate number, and manufactured date. Upon successful creation, the API will return a response indicating the result of the operation.
        /// </summary>
        /// <param name="input">The input data for creating a vehicle.</param>
        /// <returns>A task.</returns>
        [HttpPost]
        public async Task<IActionResult> Create(CreateVehicleInput input)
        {
            await _useCase.Execute(input);

            return _presenter.ActionResult;
        }
    }
}
