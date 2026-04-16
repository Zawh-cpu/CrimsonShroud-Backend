using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Gateway.Core.Entities;

namespace Gateway.Presentation.Api.v1.DataAnnotations;

public class VpnConnectionRequest
{
    [Required] public required string Location { get; set; }
    [Required] public required List<VpnProtocol> Protocols { get; set; }
}