using Kindo.Repositories;

namespace Kindo.Services
{
    public class ImpactMapService : IImpactMapService
    {
        private readonly IImpactMapRepository _impactMapRepository;

        public ImpactMapService(IImpactMapRepository impactMapRepository)
        {
            _impactMapRepository = impactMapRepository;
        }

        public async Task<object> GetUserImpactMapDataAsync(string userId)
        {
            var locations = await _impactMapRepository.GetUserImpactLocationsAsync(userId);
            return FormatForLeaflet(locations);
        }

        public async Task<object> GetGlobalImpactMapDataAsync()
        {
            var locations = await _impactMapRepository.GetGlobalLocationsAsync();
            return FormatForLeaflet(locations);
        }

        private object FormatForLeaflet(List<LocationData> locations)
        {
            return locations.Select(l => new
            {
                city = l.City,
                country = l.Country,
                count = l.Count
            }).ToList();
        }
    }
}
