using Lidemia.Core.Models.Dto.External;
using Lidemia.ExternalServices.Services.Abstract;
using Lidemia.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Lidemia.Controllers;

public class HomeController : BaseController
{
    public HomeController()
    {
    }

    [HttpGet]
    public async Task<IActionResult> Index([FromServices] ILocalGeoIpApiService grApiService, CancellationToken cancellationToken)
    {
        // var kek = await grApiService.MakeRequest(new GeoIpApiServiceRequestModel("5.130.71.209", null), cancellationToken);
        var viewModel = new HomePageViewModel();
        return View(viewModel);
    }
}