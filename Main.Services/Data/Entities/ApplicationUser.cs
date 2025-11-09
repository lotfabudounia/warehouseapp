using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Main.Services.Data.Entities
{
	public class ApplicationUser : IdentityUser
	{
    

        [StringLength(50)]
        [Display(Name = "الاسم الاول")]
        public string FirstName { get; set; }

		[StringLength(50)]
        [Display(Name = "اسم العائلة")]
        public string LastName { get; set; }

		[StringLength(15)]
        [Display(Name = "رقم لهوية")]
        public string NationalId { get; set; }

		[StringLength(50)]
		public string EmployeeNumber { get; set; }

		public int DepartmentId { get; set; }


		public byte[] ProfileImage { get; set; }

		public Nullable<bool> DarkTheme { get; set; }

		public Nullable<bool> CollapseSidebar { get; set; }

		[StringLength(50)]
		public string LogoBackgrounds { get; set; }

		[StringLength(50)]
		public string NavbarBackgrounds { get; set; }

		[StringLength(50)]
		public string SidebarBackgrounds { get; set; }

		public bool IsActiveUser { get; set; }
        public bool IsActive { get; set; }

       
        [NotMapped]
		[Display(Name = "الاسم كاملا")]
		public string FullName { get { return $"{FirstName} {LastName}"; } }

        public Nullable<bool> IsEnabled { get; set; }

       

    }
}
