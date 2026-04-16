using System.Threading.Tasks;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using CSDaw.Client.Services.v1;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace Gateway.Presentation.Api.v1.Services;

public partial class SyncService
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        WriteIndented = true
    };
    
    
    public StructKey MakeKeyStruct(Subscription subscription, ProtocolSettings protocol)
    {
        var node = JsonNode.Parse(protocol.ExtraOptions.RootElement.GetRawText())!.AsObject();

        node["Id"] = subscription.Id;
        
        return new StructKey()
        {
            Id = subscription.Id.ToString(),
            VpnLevel = subscription.Rate.VpnLevel,
            Protocol = protocol.Protocol.ToString(),
            Options = node.ToJsonString(options)
        };
    }
    
    public override async Task<SyncKeyResponse> SyncKeys(SyncKeyRequest request, ServerCallContext context)
    {
        var server = await _baseRepository.GetServerByExpressionAsync(s => s.SecretKey == request.SecretKey);
        if (server is null) throw new RpcException(new Status(StatusCode.Unauthenticated, ""));

        var protocolSettingsTemp =
            await _baseRepository.GetProtocolSettingsAsync(x => x.ServerId == server.Id && x.Protocol == VpnProtocol.Vless);
        if (protocolSettingsTemp is null) throw new RpcException(new Status(StatusCode.NotFound, ""));
        
        var allKeysBelonged = await _baseRepository.GetKeysWithVpnLevelByExpressionAsync(k => k.ServerId == server.Id);
        
        // EXPLOIT: NEED TO CREATE UNSUB SYSTEM.
        var subsKeys = await _subscriptionRepository.GetSubscriptions(
            x => x.IsActive == true && x.PayedUntil > DateTime.UtcNow,
            x => x.Include(y => y.Rate));
        
        var response = new SyncKeyResponse();
        response.Keys.AddRange(allKeysBelonged.Select(k => _vpnKeyService.GetKeyStruct(k.Key, k.VpnLevel))
            .Where(k => k is not null).ToArray());
        response.Keys.AddRange(subsKeys.Select(x => MakeKeyStruct(x, protocolSettingsTemp)));
        
        return response;
    }
}