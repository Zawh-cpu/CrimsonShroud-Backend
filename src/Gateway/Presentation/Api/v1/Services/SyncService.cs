using Gateway.Core.Interfaces;
using Gateway.Core.Interfaces.v2;
using Microsoft.Extensions.Logging;

namespace Gateway.Presentation.Api.v1.Services;

public partial class SyncService : CSDaw.Client.Services.v1.SyncService.SyncServiceBase
{
    private readonly ILogger<SyncService> _logger;
    private readonly IVpnKeyService _vpnKeyService;
    private readonly IBaseRepository _baseRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;

    public SyncService(ILogger<SyncService> logger, IVpnKeyService vpnKeyService, IBaseRepository baseRepository,
        ISubscriptionRepository subscriptionRepository)
    {
        _logger = logger;
        _vpnKeyService = vpnKeyService;
        _baseRepository = baseRepository;
        _subscriptionRepository = subscriptionRepository;
    }
}