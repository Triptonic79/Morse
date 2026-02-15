using Microsoft.AspNetCore.Mvc;
using Morse.Core.Interfaces.Repositories;
using Morse.Core.Interfaces.Services;
using Morse.Core.Models.Vessel;

namespace Morse.Api.Controllers.Vessel;

[Route("api/vessel")]
public class VesselController : BaseController
{
    private readonly IRepository<VesselEntity> _repository;

    public VesselController(IInstallationContext installationContext, IRepository<VesselEntity> repository)
        : base(installationContext)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vessels = await _repository.GetAllAsync();

        if (InstallationContext.IsVessel)
        {
            var vesselId = InstallationContext.VesselId;
            var vessel = vessels.FirstOrDefault(v => v.IMONumber == vesselId);
            return Ok(vessel is not null ? new[] { vessel } : Array.Empty<VesselEntity>());
        }

        return Ok(vessels);
    }

    [HttpGet("{id}/status")]
    public async Task<IActionResult> GetStatus(Guid id)
    {
        var vessel = await _repository.GetByIdAsync(id);
        if (vessel is null)
            return NotFound(new { Error = "Vessel not found" });

        return Ok(new
        {
            vessel.LastSyncAt,
            vessel.HasOfflineInstall,
            vessel.OfflineInstallVersion
        });
    }
}
