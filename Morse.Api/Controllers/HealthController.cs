using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Morse.Infrastructure.Data;

namespace Morse.Api.Controllers;

[ApiController]
[Route("api/health")]
[AllowAnonymous]
public class HealthController : ControllerBase
{
    private readonly MorseDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public HealthController(MorseDbContext dbContext, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var dbHealthy = false;
        try
        {
            dbHealthy = await _dbContext.Database.CanConnectAsync();
        }
        catch { }

        return Ok(new
        {
            Status = dbHealthy ? "Healthy" : "Degraded",
            Environment = _configuration["Environment"] ?? "Unknown",
            Database = dbHealthy ? "Connected" : "Unavailable",
            Timestamp = DateTime.UtcNow
        });
    }
}
