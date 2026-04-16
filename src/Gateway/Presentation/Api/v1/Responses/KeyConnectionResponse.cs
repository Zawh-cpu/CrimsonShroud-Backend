using System;
using System.Text.Json.Serialization;
using Gateway.Core.Entities;

namespace Gateway.Presentation.Api.v1.Responses;

public class KeyConnectionResponse
{
    public required Guid Id { get; set; }
    
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required VpnProtocol Protocol { get; set; }
    public required object Credentials { get; set; }
}