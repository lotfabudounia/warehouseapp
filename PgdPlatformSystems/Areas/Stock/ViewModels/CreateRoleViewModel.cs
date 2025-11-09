using System.ComponentModel.DataAnnotations;

namespace PgdPlatformSystems.Areas.Stock.ViewModels
{
    public class CreateRoleViewModel
    {
        [Required]
        [Display(Name = "مسمى الصلاحية أنجليزي")]
        public string RoleName { get; set; }
        [Required]
        [Display(Name = "مسمى الصلاحية عربي")]
        public string RoleNameAr { get; set; }

        [Required(ErrorMessage = "الوصف للصلاحية مطلوب")]
        [StringLength(400)]
        [Display(Name = "الوصف")]
        public string RoleDeitails { get; set; }

    } 
}
