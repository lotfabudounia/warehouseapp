using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
    public class AuditLog
    {
        [Key]
        public long ID { get; set; }

        [Required]
        [Display(Name = "AuditCategoryID")]
        public int AuditCategoryID { get; set; }

        [NotMapped]
        [Display(Name = "AuditCategoryID")]
        public String AuditCategoryname { get; set; }
        [Required]
        [Display(Name = "ActionDate")]
        public DateTime ActionDate { get; set; }
        [NotMapped]
        [Display(Name = "StartDate")]
        public DateTime StartDate { get; set; }

        [NotMapped]
        [Display(Name = "EndDate")]
        public DateTime EndDate { get; set; }
        [NotMapped]
        [Display(Name = "StartDate")]
        public string StartDateH { get; set; }

        [NotMapped]
        [Display(Name = "EndDate")]
        public string EndDateH { get; set; }
        [Required]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

        [NotMapped]
        [Display(Name = "FullName")]
        public string FullName { get; set; }
        [Required]
        [Display(Name = "ComputerUserName")]
        public string ComputerUserName { get; set; }
        [Required]
        [Display(Name = "IPAddress")]
        public string IPAddress { get; set; }
        [Display(Name = "Browser")]
        public string Browser { get; set; }
        [Display(Name = "URL")]
        public string URL { get; set; }
        [Display(Name = "DocumentID")]
        public Nullable<long> DocumentID { get; set; }



    }
}
