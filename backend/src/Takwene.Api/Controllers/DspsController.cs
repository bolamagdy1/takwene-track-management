using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takwene.Application.Dsps;

namespace Takwene.Api.Controllers;

[ApiController]
[Route("api/dsps")]
[AllowAnonymous]
public class DspsController(IDspService dsps) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<DspDto>> GetAll(CancellationToken ct) => dsps.GetAllAsync(ct);
}
