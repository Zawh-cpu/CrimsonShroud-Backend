
using System;
using System.Collections.Generic;
using Gateway.Application.DTOs.Connection;
using Gateway.Application.Mappers.Protocols;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Application.Factories;

public static class ProtocolConnectionFactory
{
    private static readonly Dictionary<VpnProtocol, IProtocolMapper> Mappers = new()
    {
        { VpnProtocol.Vless, new VlessMapper() }
    };

    public static IConnectionInfo CreateCredentials(ProtocolSettings credentials, Key key, Server server)
    {
        
        if (Mappers.TryGetValue(credentials.Protocol, out var mapper))
        {
            return mapper.GetCredentials(credentials, key, server);
        }
        
        throw new InvalidOperationException("Unknown protocol type");
    }
}