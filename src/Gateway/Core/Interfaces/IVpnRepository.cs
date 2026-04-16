using System;
using System.Threading.Tasks;
using Ardalis.Result;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Core.Interfaces;

public interface IVpnRepository
{
    Task<Result<object>> AddKey(Server server, Guid keyId, VpnProtocol protocol, uint vpnLevel, string options);
    Task DelKey(Server server, Guid keyId, VpnProtocol protocol);
}