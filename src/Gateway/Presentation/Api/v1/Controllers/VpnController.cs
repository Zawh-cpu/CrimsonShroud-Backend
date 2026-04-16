using Gateway.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Presentation.Api.v1.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public partial class VpnController : ControllerBase
{
    private readonly IBaseRepository _baseRepository;

    public VpnController(IBaseRepository baseRepository)
    {
        _baseRepository = baseRepository;
    }
}