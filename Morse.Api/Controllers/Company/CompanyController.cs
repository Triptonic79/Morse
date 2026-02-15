using Microsoft.AspNetCore.Mvc;
using Morse.Core.Interfaces.Repositories;
using Morse.Core.Interfaces.Services;
using Morse.Core.Models.Company;

namespace Morse.Api.Controllers.Company;

[Route("api/company")]
public class CompanyController : BaseController
{
    private readonly IRepository<CompanyEntity> _repository;

    public CompanyController(IInstallationContext installationContext, IRepository<CompanyEntity> repository)
        : base(installationContext)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var companies = await _repository.GetAllAsync();
        return Ok(companies);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CompanyEntity company)
    {
        if (InstallationContext.IsVessel)
        {
            return StatusCode(403, new
            {
                Error = "Access Denied",
                Message = "Company creation is only available on cloud installations."
            });
        }

        var created = await _repository.AddAsync(company);
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
