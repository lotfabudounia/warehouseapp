using Main.Services.Data.Entities;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace PgdPlatformSystems.Areas.Stock.ViewModels
{
    public class ManageUserRoleViewModel
    {
        public ApplicationUser applicationUser { get; set; }

        public List<SelectListItem> applicationRoles { get; set; }

        public string UserId { get; set; }
        //public List<SelectListItem> Roles { get; set; }
        public List<string> SelectedRoles { get; set; }
    }
}
