using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using Gateway.Core.Interfaces;
using Gateway.Infrastructure.Data.Config;
using Grpc.Net.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Gateway.Infrastructure.Services;

public class GrpcPool : IGrpcPool
{
    /*private HttpClientHandler httpHandler = new HttpClientHandler
    {
        // DANGEROUSLY! DEV ONLY
        ServerCertificateCustomValidationCallback = 
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };*/

    public GrpcPool(IOptions<GrpcCertsConfig> rawConfiguration)
    {
        var configuration = rawConfiguration.Value;
        
        /*var clientCert = X509Certificate2.CreateFromPemFile(
            configuration.ClientCertificate.Path,
            configuration.ClientCertificate.KeyPath
        );

        if (!clientCert.HasPrivateKey)
            throw new InvalidOperationException("Client certificate loaded without private key (HasPrivateKey=false). Check PEM key format/permissions.");
        
        var handler = new HttpClientHandler();
        handler.ClientCertificates.Add(clientCert);*/
        
        var cert = new X509Certificate2(
            configuration.ClientCertificate.PfxPath,
            configuration.ClientCertificate.PfxPassword,
            X509KeyStorageFlags.MachineKeySet |
            X509KeyStorageFlags.EphemeralKeySet
        );
        
        Console.WriteLine(cert.HasPrivateKey);
        Console.WriteLine(cert.Subject);
        
        _grpcHandler = new SocketsHttpHandler
        {
            PooledConnectionIdleTimeout = TimeSpan.FromMinutes(5),
            KeepAlivePingDelay = TimeSpan.FromSeconds(30),
            KeepAlivePingTimeout = TimeSpan.FromSeconds(15),
            EnableMultipleHttp2Connections = true,
            MaxConnectionsPerServer = 100,

            SslOptions = new System.Net.Security.SslClientAuthenticationOptions
            {
                EnabledSslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                ClientCertificates = new X509CertificateCollection
                {
                    cert
                }
            }
        };
    }
    
    private readonly ConcurrentDictionary<string, GrpcChannel> _pool = new();
    private readonly SocketsHttpHandler _grpcHandler;
    
    public GrpcChannel Get(string address)
    {
        return _pool.GetOrAdd(address, _ => GrpcChannel.ForAddress(address, new GrpcChannelOptions
        {
            HttpHandler = _grpcHandler
        }));
    }
}