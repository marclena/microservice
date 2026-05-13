using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.CreateVehicles;
using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.Vehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases
{
    public class CreateVehiclePresenter :
     ICreateVehicleOutputPort,
     IWebApiPresenter
    {
        public IActionResult ActionResult { get; private set; } = new NoContentResult();

        public void StandardHandle(CreateVehicleOutput response)
        {
            if ((bool)!response?.Success)
            {
                ActionResult = new BadRequestObjectResult(response.ErrorMessage);
                return;
            }

            ActionResult = new OkObjectResult(response);
        }

        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(message);
        }
    }
}
