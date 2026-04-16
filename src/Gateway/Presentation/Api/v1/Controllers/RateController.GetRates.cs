using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Presentation.Api.v1.Controllers;

public partial class RateController
{
    [HttpGet("rates")]
    public async Task<IActionResult> GetRatesAsync()
    {
        return new OkObjectResult(await _baseRepository.GetRatesByExpressionAsync(r => r.IsPrivate == false));
    }
}