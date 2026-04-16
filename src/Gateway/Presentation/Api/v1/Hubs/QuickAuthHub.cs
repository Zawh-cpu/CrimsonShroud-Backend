using System;
using System.Threading.Tasks;
using Gateway.Core.Entities;
using Gateway.Core.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace Gateway.Presentation.Api.v1.Hubs;

public class QuickAuthHub : Hub
{
    private readonly IQuickAuthService _quickAuthService;
    
    public QuickAuthHub(IQuickAuthService quickAuthService)
    {
        _quickAuthService = quickAuthService;
    }
    
    public async Task SubscribeToSession(string sessionId)
    {
        var session = _quickAuthService.GetSession(sessionId);
        
        if (session == null || (session is not null && (session.ExpiresAt < DateTime.UtcNow || session.Status != QuickAuthStatus.Pending)))
            throw new HubException("Session not found");
        
        await Groups.AddToGroupAsync(Context.ConnectionId, session!.SessionId);
    }
}