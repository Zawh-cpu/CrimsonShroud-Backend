using System.Text.Json;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;
using System.Text.RegularExpressions;

namespace Gateway.Application.Factories;

public static class KeyFactories
{
    public static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var result = Regex.Replace(input, @"([A-Z]+)([A-Z][a-z])", "$1_$2");
        result = Regex.Replace(result, @"([a-z\d])([A-Z])", "$1_$2");

        return result.ToLower();
    }
    
    private static Dictionary<VpnProtocol, string> ProtocolsName = new()
    {
        [VpnProtocol.Vless] = "vless"
    };
    
    public static string? MakeStandardConnectionString(Key key, string name = "")
    {
        if (key.ProtocolSettings is null || key.Server is null) return null;
        if (!ProtocolsName.TryGetValue(key.Protocol, out var protocolName)) return null;
        
        var extras = key.ProtocolSettings.ExtraConnectionOptions.Deserialize<Dictionary<string, string>>();
        if (extras is null) return null;
        
        var result = $"{protocolName}://{key.Id}@{key.Server.IpV4Address}:{key.ProtocolSettings.Port}?{string.Join("&", extras.Select(x => $"{ToSnakeCase(x.Key)}={x.Value}"))}#{name}";
        return result;
    }
}