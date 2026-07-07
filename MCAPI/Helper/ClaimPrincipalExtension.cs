using System.Security.Claims;

namespace MCAPI.Helper
{
    public static class ClaimPrincipalExtension
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(value, out var userId))
                throw new UnauthorizedAccessException("Invalid user id claim");

            return userId;
        }

        public static string GetEmail(this ClaimsPrincipal user)
        {
            return user.FindFirstValue(ClaimTypes.Email);
        }

        public static bool IsInRole(this ClaimsPrincipal user, string role)
        {
            return user.Claims.Any(c =>
                c.Type == ClaimTypes.Role &&
                c.Value.Equals(role, StringComparison.OrdinalIgnoreCase));
        }
    }
}
