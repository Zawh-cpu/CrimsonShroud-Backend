using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Ardalis.Result;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;
using Gateway.Presentation.Api.v1.DataAnnotations;
using Gateway.Application.Factories;
using Gateway.Core.Constants;
using Gateway.Presentation.Api.v1.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gateway.Presentation.Api.v1.Controllers;

public partial class KeyController
{
    [HttpGet("{keyId:guid}/connect")]
    [Authorize]
    public async Task<IActionResult> GetConnectionAsync(Guid keyId)
    {
        var user = await _userService.GetUserFromContext(User, x => x.Include(u => u.Role));
        if (user?.Role is null)
            return OftenErrors.InvalidUser;
        
        var key = await _baseRepository.GetKeyByIdAsync(keyId, x => x.Include(k => k.Server));
        if (key?.Server is null || (key.UserId != user.Id && !user.HasAccess(UserRights.ManageKeys)))
            return OftenErrors.KeyNotFound;

        var sets = await _baseRepository.GetProtocolSettingsAsync(p => p.ServerId == key.ServerId && p.Protocol == key.Protocol);
        if (sets is null)
            return OftenErrors.ProtocolNotFound;

        var creds = ProtocolConnectionFactory.CreateCredentials(sets, key, key.Server);
        
        return Ok(new KeyConnectionResponse()
        {   
            Id = key.Id,
            Protocol = key.Protocol,
            Credentials = creds
        });
    }
}