using Gateway.Core.Interfaces;
using Gateway.Core.Interfaces.v2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Gateway.Presentation.Api.v1.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public partial class SubscriptionController : ControllerBase
{
    private readonly ILogger<SubscriptionController> _logger;
    private readonly IBaseRepository _baseRepository;
    private readonly ISubscriptionService _subscriptionService;
    private readonly ISubscriptionRepository _subscriptionRepository;
    
    public SubscriptionController(ILogger<SubscriptionController> logger,
        IBaseRepository baseRepository,
        ISubscriptionService subscriptionService,
        ISubscriptionRepository subscriptionRepository
        )
    {
        _logger = logger;
        _baseRepository = baseRepository;
        _subscriptionService = subscriptionService;
        _subscriptionRepository = subscriptionRepository;
    }
}