using System;
using System.Collections.Generic;
using Gateway.Core.Interfaces;

namespace Gateway.Infrastructure.Services;

public class VpnService : IVpnService
{
    public Dictionary<Guid, List<string>> Connections { get; set; } = new();

    // { UUID: [ServerUUID, ServerUUID, ...] }

    private readonly IBaseRepository _baseRepository;

    private readonly IVpnRepository _vpnRepository;

    public VpnService(IBaseRepository baseRepository, IVpnRepository vpnRepository)
    {
        _baseRepository = baseRepository;
        _vpnRepository = vpnRepository;
    }
}