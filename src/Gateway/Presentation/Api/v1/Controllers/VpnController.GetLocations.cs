using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Entities_Location = Gateway.Core.Entities.Location;

namespace Gateway.Presentation.Api.v1.Controllers;

public partial class VpnController
{
    [HttpGet("locations")]
    [Authorize]
    public async Task<Entities_Location[]> GetLocationsAsync()
    {
        var locations = await _baseRepository.GetAvailableLocations();
        return locations.Select(x => new Entities_Location()
        {
            City = x.City,
            Country = x.Country
        }).ToArray();
    }
}