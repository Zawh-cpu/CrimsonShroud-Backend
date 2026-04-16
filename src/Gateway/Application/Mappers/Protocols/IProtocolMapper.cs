using System.Text.Json;
using Gateway.Application.DTOs.Connection;
using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Application.Mappers.Protocols;

public interface IProtocolMapper
{
    public IConnectionInfo GetCredentials(ProtocolSettings settings, Key key, Server server);
}