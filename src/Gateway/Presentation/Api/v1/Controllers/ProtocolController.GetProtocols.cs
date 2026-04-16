using System;
using System.Linq;
using Gateway.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Presentation.Api.v1.Controllers;

public partial class ProtocolController
{
    [HttpGet("available")]
    public IActionResult GetProtocolsAsync()
    {
        return Ok(Enum.GetValues<VpnProtocol>().Select(x => x.ToString()));
    }
}