using GtMotive.Estimate.Microservice.ApplicationCore.UseCases.ReturnVehicles;
using Microsoft.AspNetCore.Mvc;

namespace GtMotive.Estimate.Microservice.Api.UseCases
{
    public class ReturnVehiclePresenter :
   IReturnVehicleOutputPort,
    IWebApiPresenter
    {
        public IActionResult ActionResult { get; private set; } = new NoContentResult();

        public void NotFoundHandle(string message)
        {
            ActionResult = new NotFoundObjectResult(message);
        }

        public void StandardHandle(ReturnVehicleOutput response)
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
