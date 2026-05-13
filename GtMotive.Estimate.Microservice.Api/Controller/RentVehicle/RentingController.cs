using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controller.RentVehicle
{
    [ApiController]
    [Route("api/renting")]
    public class RentingController(
        IUseCase<RentVehicleInput> useCase,
        RentVehiclePresenter presenter) : ControllerBase
    {
        private readonly IUseCase<RentVehicleInput> _useCase = useCase;
        private readonly RentVehiclePresenter _presenter = presenter;

        [HttpPost]
        public async Task<IActionResult> Create(RentVehicleInput input)
        {
            await _useCase.Execute(input);

            return _presenter.ActionResult;
        }
    }
}
