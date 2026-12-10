// Created on 10/12/2026 17:49 by Laserson

using Lidemia.Core.Models.Localization;
using Lidemia.Core.Models.Misc;

namespace Lidemia.Core.Models.Dto.External;

public record LocalGeoIpApiServiceResponseModel
(
    LocalizableString City,
    LocalizableString Region,
    LocalizableString Country,
    LatLngModel Location
);