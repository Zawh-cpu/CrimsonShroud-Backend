using System.Threading.Tasks;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface IVpnServerManager
{
    Task <Server?> GetAvailableServerAsync(string location, VpnProtocol protocol);
}