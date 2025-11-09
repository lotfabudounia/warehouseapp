using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IAuthorizationFilter = Microsoft.AspNetCore.Mvc.Filters.IAuthorizationFilter;

namespace PgdPlatformSystems.Models
{

    public class ClaimRequirementAttribute : TypeFilterAttribute
    {
        public ClaimRequirementAttribute(string claimType, string claimValue) : base(typeof(ClaimRequirementFilter))
        {
            Arguments = new object[] { new Claim(claimType, claimValue) };
        }
    }

    public class ClaimRequirementFilter : IAuthorizationFilter
    {
        readonly Claim _claim;

        public ClaimRequirementFilter(Claim claim)
        {
            _claim = claim;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            GetPermissons getPermissons = new GetPermissons();
            string permission = _claim.Value;
            if(string.IsNullOrEmpty(permission))
			{
                permission = context.RouteData.Values["controller"].ToString() + "." + context.RouteData.Values["action"].ToString();
            }

            if (!getPermissons.GetUserPermission(permission, context.HttpContext.User.Identity.GetUserId()))
            {
                try
                {
                    var areaName = context.RouteData.Values["area"].ToString();
                    areaName = string.IsNullOrEmpty(areaName) ? "hr" : areaName;
                    context.HttpContext.Session.SetString("area", areaName);
                    context.Result = new ForbidResult();
                }
                catch
                {
     
                    context.Result = new ForbidResult();
                }
            }
        }
    }


}
