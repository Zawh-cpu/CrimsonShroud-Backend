using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Gateway.Core.Entities;
using Gateway.Core.Interfaces;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Infrastructure.Services;

public class VpnServerManager : IVpnServerManager
{
    private readonly IBaseRepository _baseRepository;

    public VpnServerManager(IBaseRepository baseRepository)
    {
        _baseRepository = baseRepository;
    }
    
    public async Task<Server?> GetAvailableServerAsync(string location, VpnProtocol protocol)
    {
        //var servers = await _baseRepository.GetS
        var servers = await _baseRepository.GetServersByLocationAndProtocolsAsync(location, [protocol]);
        return (servers ?? new List<Server>()).FirstOrDefault();
    }
}