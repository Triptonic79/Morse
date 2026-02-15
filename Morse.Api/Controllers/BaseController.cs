using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Morse.Core.Interfaces.Services;

namespace Morse.Api.Controllers;

[ApiController]
[Authorize]
public abstract class BaseController : ControllerBase
{
    protected readonly IInstallationContext InstallationContext;

    protected BaseController(IInstallationContext installationContext)
    {
        InstallationContext = installationContext;
    }

    protected IActionResult CheckAccess(string module, string action)
    {
        if (InstallationContext.IsVessel && !InstallationContext.CanAccess(module, action))
        {
            var permission = InstallationContext.CanAccess(module, action);
            return StatusCode(403, new
            {
                Error = "Access Denied",
                Message = $"The action '{action}' on module '{module}' is not available on vessel installations. This feature is only accessible from the cloud environment.",
                InstallationType = "Vessel",
                Module = module,
                Action = action
            });
        }

        if (!InstallationContext.CanAccess(module, action))
        {
            return StatusCode(403, new
            {
                Error = "Permission Denied",
                Message = $"You do not have permission to perform '{action}' on module '{module}'.",
                Module = module,
                Action = action
            });
        }

        return null!;
    }
}
