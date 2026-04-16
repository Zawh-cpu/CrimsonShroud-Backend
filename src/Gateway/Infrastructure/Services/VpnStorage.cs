using System;
using System.Collections.Generic;
using Gateway.Core.Interfaces;

namespace Gateway.Infrastructure.Services;

public class VpnStorage : IVpnStorage
{
    public Dictionary<Guid, List<string>> Connections { get; set; } = new();
}