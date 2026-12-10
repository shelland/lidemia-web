// Created on 10/12/2026 17:16 by Laserson

using Lidemia.Core.Extensions;
using Lidemia.Core.Models.Configuration;
using Lidemia.Core.Models.Dto.External;
using Lidemia.Core.Models.Service;
using Lidemia.ExternalServices.Services.Abstract;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Scrutor;

namespace Lidemia.ExternalServices.Services;

[ServiceDescriptor<ILocalGeoIpApiService>(ServiceLifetime.Singleton)]
public class LocalGeoIpApiService : ILocalGeoIpApiService
{
    private readonly IHttpClientFactory httpClientFactory;
    private readonly IOptions<LocalServicesSettingsModel> options;

    public LocalGeoIpApiService(IHttpClientFactory httpClientFactory, IOptions<LocalServicesSettingsModel> options)
    {
        this.httpClientFactory = httpClientFactory;
        this.options = options;
    }

    public string BaseApiUrl => this.options.Value.GeoIpService.BaseUrl;

    public async Task<ResultInfo<LocalGeoIpApiServiceResponseModel>> MakeRequest(GeoIpApiServiceRequestModel request, CancellationToken cancellationToken)
    {
        using var client = this.httpClientFactory.CreateClient(nameof(LocalGeoIpApiService));
        var finalUrl = $"{BaseApiUrl}{request.Ip}";

        var response = (await client.GetFromJsonAsync<LocalGeoIpApiServiceResponseModel>(finalUrl, cancellationToken)).NotNull();

        return new ResultInfo<LocalGeoIpApiServiceResponseModel>(response);
    }
}