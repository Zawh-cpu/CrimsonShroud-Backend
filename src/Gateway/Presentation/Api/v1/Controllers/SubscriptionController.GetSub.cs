using System.Text;
using Gateway.Application.Factories;
using Gateway.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Gateway.Presentation.Api.v1.Controllers;

public partial class SubscriptionController
{
    [HttpGet("{subId:guid}/{secret}")]
    public async Task<IActionResult> GetSub([FromRoute] Guid subId, [FromRoute] string secret)
    {
        //Need to create sub-s key
        var realSub = await _subscriptionRepository.GetSubscription(x => x.Id == subId && x.Secret == secret && x.PayedUntil > DateTime.UtcNow);
        if (realSub is null) return NotFound();
        
        var sub = await _subscriptionService.GetSubscriptionByUserIdAsync(realSub.UserId);
        var allServers = await _baseRepository.GetServersByExpressionAsync(x => x.IsAvailable == true,
            x => x.Include(k => k.ProtocolSettings)
                .Include(k => k.Location));

        if (allServers is null) return StatusCode(418, new { message = "no servers found" });
        
        foreach (var srv in allServers)
        {
            foreach (var proto in srv.ProtocolSettings)
            {
                var tmp = KeyFactories.MakeStandardConnectionString(new Key()
                {
                    ProtocolSettings = proto,
                    Server = srv,
                    Id = realSub.Id,
                    Protocol = proto.Protocol,
                    UserId = realSub.UserId,
                    Status = KeyStatus.Enabled,
                    ServerId = srv.Id
                }, name: $"CRS - #{srv.Location?.Title}");
                if (tmp is not null)
                {
                    sub.Add(tmp);
                }
            }
        }
        
        byte[] plainTextBytes = Encoding.UTF8.GetBytes(string.Join("\n", sub));
        string base64String = Convert.ToBase64String(plainTextBytes);
        
        Response.Headers["profile-title"] = "base64:Q3JpbXNvblNocm91ZA==";
        Response.Headers["profile-update-interval"] = "5";
        
        return new OkObjectResult(base64String);
    }
}