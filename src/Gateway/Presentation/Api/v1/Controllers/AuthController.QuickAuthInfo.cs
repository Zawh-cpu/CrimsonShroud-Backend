using System;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Presentation.Api.v1.Controllers;

public partial class AuthController
{
    [HttpGet("quick-auth/{qaId:guid}/info")]
    public IActionResult QuickAuthInfo(Guid qaId)
    {
        var session = _quickAuth.GetSession(qaId.ToString());
        if (session is null) return NotFound();
        
        return Ok(new { Id = qaId, Variants = session.Variants });
    }
}