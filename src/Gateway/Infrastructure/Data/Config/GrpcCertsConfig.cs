namespace Gateway.Infrastructure.Data.Config;

public class ClientCertificatesConfig
{
    public required string Path { get; set; }
    public required string KeyPath { get; set; }
    public required string PfxPath { get; set; }
    public required string PfxPassword { get; set; }
}

public class GrpcCertsConfig
{
    public required ClientCertificatesConfig ClientCertificate { get; set; }
}