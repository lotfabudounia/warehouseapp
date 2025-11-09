using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class PermissionViewModel
    {
        public Guid Id { get; set; }

        public string TitleAr { get; set; }
        public bool IsEnabledExpiration { get; set; }

        public string Name { get; set; }
        public Guid? ParentID { get; set; }

        public virtual List<PermissionViewModel> treejs { get; set; }

    }
}
