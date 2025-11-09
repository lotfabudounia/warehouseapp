using Main.Services.Data.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class UsersModel
    {
        public string Id { get; set; }
        [Required]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public string EmployeeNumber { get; set; }
        public int DepartmentId { get; set; }
        public string PhoneNumber { get; set; }
        public string CreatedBy { get; set; }

        public bool IsActive { get; set; }

        [Display(Name = "Image")]
        public byte[] UserImage { get; set; }
        public bool DarkTheme { get; set; }

        public bool CollapseSidebar { get; set; }

        public string LogoBackgrounds { get; set; }

        public string NavbarBackgrounds { get; set; }
        public string SidebarBackgrounds { get; set; }
         

    }
}
