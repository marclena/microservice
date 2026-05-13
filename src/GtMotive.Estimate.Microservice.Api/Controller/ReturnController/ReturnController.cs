using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controller.ReturnController
{
    [ApiController]
    [Route("api/return")]
    public class ReturnController(
        IUseCase<ReturnVehicleInput> useCase,
        ReturnVehiclePresenter presenter) : ControllerBase
    {
        private readonly IUseCase<ReturnVehicleInput> _useCase = useCase;
        private readonly ReturnVehiclePresenter _presenter = presenter;

        [HttpPost]
        public async Task<IActionResult> Create(ReturnVehicleInput input)
        {
            await _useCase.Execute(input);

            return _presenter.ActionResult;
        }
    }
}
