using System.Threading.Tasks;
using GtMotive.Estimate.Microservice.Api.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ListVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.Controller
{
    [ApiController]
    [Route("api/vehicles")]
    public class ListVehicleController(
        IUseCase<ListVehicleInput> useCase,
        ListVehiclePresenter presenter) : ControllerBase
    {
        private readonly IUseCase<ListVehicleInput> _useCase = useCase;
        private readonly ListVehiclePresenter _presenter = presenter;

        [HttpGet]
        public async Task<IActionResult> List()
        {
            await _useCase.Execute(new ListVehicleInput());

            return _presenter.ActionResult;
        }
    }
}
