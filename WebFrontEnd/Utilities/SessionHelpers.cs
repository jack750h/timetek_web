using Model;
using System.Net;
using System.Web.Mvc;
using System.Web.Routing;
namespace WebFrontEnd.Utilities
{
    public class AllUsersAuthorizeAttribute : AuthorizeAttribute
    {
        public AllUsersAuthorizeAttribute()
        {
            Roles = string.Join(",", UserRole.Admin, UserRole.ReadWrite, UserRole.ReadOnly);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                // Authenticated but not authorized
                filterContext.Result = new RedirectResult("/Account/NoPermission");
            }
            else
            {
                // Not authenticated
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }

    public class ReadWriteAuthorizeAttribute : AuthorizeAttribute
    {
        public ReadWriteAuthorizeAttribute()
        {
            Roles = string.Join(",", UserRole.Admin, UserRole.ReadWrite);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                // Authenticated but not authorized
                filterContext.Result = new RedirectResult("/Account/NoPermission");
            }
            else
            {
                // Not authenticated
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }

    public class AdminAuthorizeAttribute : AuthorizeAttribute
    {
        public AdminAuthorizeAttribute()
        {
            Roles = string.Join(",", UserRole.Admin);
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                // Authenticated but not authorized
                filterContext.Result = new RedirectResult("/Account/NoPermission");
            }
            else
            {
                // Not authenticated
                base.HandleUnauthorizedRequest(filterContext);
            }
        }
    }
}