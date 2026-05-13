using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.RentVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases
{
    public class RentVehiclePresenter :
  IRentVehicleOutputPort,
     IWebApiPresenter
    {
        public IActionResult ActionResult { get; private set; } = new NoContentResult();

        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(message);
        }

        public void StandardHandle(RentVehicleOutput response)
        {
            if ((bool)!response?.Success)
            {
                ActionResult = new BadRequestObjectResult(response.ErrorMessage);
                return;
            }

            ActionResult = new OkObjectResult(response);
        }
    }
}
