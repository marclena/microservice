using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ListVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases
{
    public class ListVehiclePresenter :
     IListVehicleOutputPort,
     IWebApiPresenter
    {
        public IActionResult ActionResult { get; private set; } = new NoContentResult();

        public void StandardHandle(ListVehicleOutput response)
        {
            ActionResult = new OkObjectResult(response?.Vehicles);
        }

        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(message);
        }
    }
}
