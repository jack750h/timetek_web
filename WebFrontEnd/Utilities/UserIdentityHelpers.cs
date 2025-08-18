using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace WebFrontEnd.Utilities
{
    public static class UserIdentityHelpers
    {
        public static bool IsAdmin(this ClaimsPrincipal user)
        {
            return user != null && (user.HasClaim(c => c.Type == ClaimTypes.Role && c.Value == "Admin"));
        }

        public static bool IsReadWrite(this ClaimsPrincipal user)
        {
            return user != null && (user.HasClaim(c => c.Type == ClaimTypes.Role && (c.Value == "ReadWrite" || c.Value == "Admin")));
        }
    }
}