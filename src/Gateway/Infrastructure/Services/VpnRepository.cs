using Ardalis.Result;
using Grpc.Core;
using CSDaw.Services.v1;
using Gateway.Core.Entities;
using Gateway.Core.Interfaces;
using Gateway.Infrastructure.Data.Entities;
using AddKeyRequest = CSDaw.Services.v1.AddKeyRequest;

namespace Gateway.Infrastructure.Services;

public class VpnRepository : IVpnRepository
{
    private readonly IGrpcPool _grpcPool;
    
    public VpnRepository(IGrpcPool grpcPool)
    {
        _grpcPool = grpcPool;
    }
    
    private async Task<Result<TResponse>> MakeRequest<TRequest, TResponse>(Func<TRequest, CallOptions, AsyncUnaryCall<TResponse>> grpcMethod, TRequest request)
    {
        try
        {
            var call = grpcMethod(request, new CallOptions());
            var response = await call.ResponseAsync;
            var status = call.GetStatus();

            Console.WriteLine($"Status: {status.StatusCode}");
            if (status.StatusCode != StatusCode.OK)
            {
                return Result.Error();
            }

            return response;
        }
        catch (RpcException ex)
        {
            Console.WriteLine(ex.ToString());
            return Result.Error(ex.Message);
        }

        return Result.Error();
    }
    
    public async Task<Result<object>> AddKey(Server server, Guid keyId, VpnProtocol protocol, uint vpnLevel, string options)
    {
        var channel = _grpcPool.Get($"https://{server.IpV4Address}:{server.DawPort}");

        var client = new KeyService.KeyServiceClient(channel);

        var keyCommand = new AddKeyRequest()
        {
            Id = keyId.ToString(),
            VpnLevel = vpnLevel,
            Protocol = protocol.ToString().ToLower(),
            Options = options.ToLower(),
        };
        
        var result = await MakeRequest(client.AddKeyAsync, keyCommand);
        return result.Map();
    }

    public async Task DelKey(Server server, Guid keyId, VpnProtocol protocol)
    {
        var channel = _grpcPool.Get($"https://{server.IpV4Address}:{server.DawPort}");

        var client = new KeyService.KeyServiceClient(channel);

        var keyCommand = new DelKeyRequest()
        {
            Id = keyId.ToString(),
            Protocol = protocol.ToString().ToLower(),
        };
        
        _ = await MakeRequest(client.DelKeyAsync, keyCommand);
    }
}