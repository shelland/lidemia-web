// Created on 11/12/2026 13:20 by Laserson

using Lidemia.Common.Mapper;
using Lidemia.Core.Models.Domain;
using Lidemia.DataAccess.Repository.Abstract;
using Scrutor;

namespace Lidemia.Logic;

[ServiceDescriptor<InMemoryDictionaries>(ServiceLifetime.Singleton)]
public class InMemoryDictionaries
{
    private readonly IServiceScopeFactory serviceScopeFactory;
    private readonly IRegionMapper regionMapper;
    private readonly ICityMapper cityMapper;

    public IDictionary<long, RegionModel> Regions { get; private set; } = new Dictionary<long, RegionModel>();

    public IDictionary<long, CityModel> Cities { get; private set; } = new Dictionary<long, CityModel>();

    public InMemoryDictionaries(IServiceScopeFactory serviceScopeFactory, IRegionMapper regionMapper, ICityMapper cityMapper)
    {
        this.serviceScopeFactory = serviceScopeFactory;
        this.regionMapper = regionMapper;
        this.cityMapper = cityMapper;
    }

    public async Task Init()
    {
        await using var scope = this.serviceScopeFactory.CreateAsyncScope();
        var regionRepository = scope.ServiceProvider.GetRequiredService<IRegionRepository>();
        var cityRepository = scope.ServiceProvider.GetRequiredService<ICityRepository>();

        var regions = await regionRepository.GetRegions(null, CancellationToken.None);
        Regions = regions.ToDictionary(x => x.Id, x => this.regionMapper.Map(x));

        var cities = await cityRepository.GetCities(null, CancellationToken.None);
        Cities = cities.ToDictionary(x => x.Id, x => this.cityMapper.Map(x));
    }
}