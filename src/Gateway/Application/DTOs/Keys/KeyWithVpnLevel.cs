using Gateway.Infrastructure.Data.Entities;

namespace Gateway.Application.DTOs.Keys;

public record KeyWithVpnLevel(Key Key, uint VpnLevel);