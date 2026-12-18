using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;

namespace PsnClient.PlaygroundApi.Controllers;

public abstract class PsnControllerBase : ControllerBase
{
    protected bool TryGetBearerToken(out string token, out ActionResult? unauthorizedResult)
    {
        var headerValue = Request.Headers.Authorization.ToString();
        if (AuthenticationHeaderValue.TryParse(headerValue, out var authHeader) &&
            authHeader.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(authHeader.Parameter))
        {
            token = authHeader.Parameter.Trim();
            unauthorizedResult = null;
            return true;
        }

        token = string.Empty;
        unauthorizedResult = Unauthorized(new
        {
            error = "Missing or invalid Bearer token. Authenticate via POST /api/auth/npsso and paste the access_token in Swagger Authorize.",
            statusCode = StatusCodes.Status401Unauthorized
        });
        return false;
    }
}
