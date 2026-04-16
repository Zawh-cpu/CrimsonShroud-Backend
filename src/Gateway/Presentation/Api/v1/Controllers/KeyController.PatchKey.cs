using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Ardalis.Result;
using Gateway.Core.Entities;
using Gateway.Infrastructure.Data.Entities;
using Gateway.Core.Constants;
using Gateway.Presentation.Api.v1.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gateway.Presentation.Api.v1.Controllers;

public partial class KeyController
{
    [HttpPatch("{keyId:guid}")]
    [Authorize]
    public async Task<IActionResult> PatchKeyAsync(Guid keyId, [FromBody] PatchKeyRequest request)
    {
        var user = await _userService.GetUserFromContext(User, x => x.Include(u => u.Role));
        if (user?.Role is null)
            return OftenErrors.InvalidUser;
        
        var key = await _baseRepository.GetKeyByIdAsync(keyId, x => x.Include(k => k.Server));
        if (key?.Server is null || (key.UserId != user.Id && !user.HasAccess(UserRights.ManageKeys)))
            return OftenErrors.KeyNotFound;

        bool modified = false;

        if (request.Name is not null)
        {
            key.Name = request.Name;
            modified = true;
        }

        if (modified)
            await _baseRepository.SaveContextAsync();
        
        return Ok();
    }
}