using System.Net;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace Spotify.Filters;

public class Authorization : Attribute, IAuthorizationFilter
{
    private readonly string[] UserTypeRequest;

    public Authorization(params string[] Roles)
    {
        UserTypeRequest = Roles;
    }
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var claims = context.HttpContext.User.Claims;
        var IdUtente = claims.FirstOrDefault(c => c.Type == "IdUserLogged")?.Value;
        var UserType = claims.FirstOrDefault(c => c.Type == "UserTypeLogged")?.Value;
        if (IdUtente is null || !UserTypeRequest.Contains(UserType))
        {
            context.Result = new StatusCodeResult((int)HttpStatusCode.Forbidden);
        }
    }
}
