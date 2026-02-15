using Microsoft.AspNetCore.Mvc;
using Morse.Core.Interfaces.Repositories;
using Morse.Core.Interfaces.Services;
using Morse.Core.Models.Global;

namespace Morse.Api.Controllers.Global;

[Route("api/global/pas")]
public class PasController : BaseController
{
    private readonly IRepository<PasTenant> _repository;

    public PasController(IInstallationContext installationContext, IRepository<PasTenant> repository)
        : base(installationContext)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (InstallationContext.IsVessel)
        {
            return StatusCode(403, new
            {
                Error = "Access Denied",
                Message = "PAS tenant management is only available on cloud installations."
            });
        }

        var tenants = await _repository.GetAllAsync();
        return Ok(tenants);
    }
}
