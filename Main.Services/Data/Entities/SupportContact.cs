using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
   public class SupportContact
    {
        [Key]
        public int Id { get; set; }
        [StringLength(500)]
        [Display(Name = "HeaderTextAr")]
        public string HeaderTextAr { get; set; }
        [StringLength(500)]
        [Display(Name = "HeaderTextEn")]
        public string HeaderTextEn { get; set; }
        [StringLength(500)]
        [Display(Name = "PersonTextAr")]
        public string PersonTextAr { get; set; }
        [StringLength(500)]
        [Display(Name = "PersonTextEn")]
        public string PersonTextEn { get; set; }
        [StringLength(50)]
        [Display(Name = "PersonPhone")]
        public string PersonPhone { get; set; }
        [StringLength(500)]
        [Display(Name = "Email")]
        public string Email { get; set; }
        [StringLength(500)]
        [Display(Name = "WebSite")]
        public string WebSite { get; set; }
        [StringLength(500)]
        [Display(Name = "Address")]
        public string Address { get; set; }
        [StringLength(500)]
        [Display(Name = "AddressEn")]
        public string AddressEn { get; set; }

        public string CreatedBy { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }

        public Nullable<System.DateTime> UpdatedOn { get; set; }
    }
}
