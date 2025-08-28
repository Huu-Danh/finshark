using System.Security.Claims;

namespace api.Extentions
{
    public static class ClaimExtentions
    {
        public static string? GetUsername(this ClaimsPrincipal user)
        {
            return user.Claims.SingleOrDefault(x => x.Type == ClaimTypes.GivenName)?.Value;
        }

    }
}
