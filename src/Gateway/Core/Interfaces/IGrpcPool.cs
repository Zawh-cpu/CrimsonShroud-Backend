using Grpc.Net.Client;

namespace Gateway.Core.Interfaces;

public interface IGrpcPool
{
    GrpcChannel Get(string address);
}