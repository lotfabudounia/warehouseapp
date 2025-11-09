using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PgdPlatformSystems.Areas.Stock.ViewModels
{


    public class UserWithRolesVm
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public List<RoleVm> Groups { get; set; } = new();
    }

    
}


