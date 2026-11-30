using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ABCRetailers.Services
{
    public static class AuthSession
    {
        public const string SessUserId = "UserId";
        public const string SessUsername = "Username";
        public const string SessRole = "Role";

        public static void SignIn(HttpContext ctx, Guid userId, string username, string role)
        {
            ctx.Session.SetString(SessUserId, userId.ToString());
            ctx.Session.SetString(SessUsername, username);
            ctx.Session.SetString(SessRole, role);
        }

        public static void SignOut(HttpContext ctx)
        {
            ctx.Session.Remove(SessUserId);
            ctx.Session.Remove(SessUsername);
            ctx.Session.Remove(SessRole);
        }

        public static bool IsLoggedIn(HttpContext ctx)
        {
            return ctx.Session.GetString(SessUserId) != null;
        }

        public static Guid? GetUserId(HttpContext ctx)
        {
            var id = ctx.Session.GetString(SessUserId);
            if (id == null) return null;
            return Guid.Parse(id);
        }

        public static string? GetRole(HttpContext ctx)
        {
            return ctx.Session.GetString(SessRole);
        }

        public static string? GetUsername(HttpContext ctx)
        {
            return ctx.Session.GetString(SessUsername);
        }
    }

    public class RoleAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string _requiredRole;

        public RoleAuthorizeAttribute(string role)
        {
            _requiredRole = role;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var http = context.HttpContext;
            var role = http.Session.GetString(AuthSession.SessRole);

            if (role == null || !role.Equals(_requiredRole, StringComparison.OrdinalIgnoreCase))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}
