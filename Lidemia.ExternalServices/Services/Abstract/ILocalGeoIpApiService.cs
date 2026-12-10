// Created on 10/12/2026 17:50 by Laserson

using Lidemia.Core.Models.Dto.External;

namespace Lidemia.ExternalServices.Services.Abstract;

public interface ILocalGeoIpApiService : IExternalApiService<GeoIpApiServiceRequestModel, LocalGeoIpApiServiceResponseModel>;