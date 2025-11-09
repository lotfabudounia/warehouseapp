using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    //مسؤولين المستودع
    public class WarehouseOfficials
    {
         
        [Key]
        public long WarehouseOfficialID { get; set; }

        [Required]
        [ForeignKey("Warehouse")]
        [Display(Name = "المستودع")]
        public long WarehouseID { get; set; } 
         
        [Required]
        [Display(Name = "رقم هوية المسؤول")]
        public string HR_EMP_ID { get; set; }

        [NotMapped]
        [Display(Name = "إسم المسؤول")]
        public string EmployeeName { get; set; }
         
        [NotMapped]
        [Display(Name = "رتبة المسؤول")]
        public string LevelName { get; set; }

        [Required]
        [ForeignKey("WarehouseOfficialType")]
        [Display(Name = "نوع المسؤولية")]
        public long WarehouseOfficialTypeID { get; set; }

        [Required]
        [Display(Name = "تاريخة البداية ميلادي")]
        public DateTime StartDateG { get; set; }

        [NotMapped]
        [Display(Name = "تاريخة البداية ميلادي")]
        public string StartDate { get; set; }

        [Required]
        [Display(Name = "تاريخ النهاية ميلادي")]
        public DateTime EndDateG { get; set; }

        [NotMapped]
        [Display(Name = "تاريخة النهاية ميلادي")]
        public string EndDate { get; set; }


        [Display(Name = "تاريخ البداية هجري")]
        public string StartDateH { get; set; }
         
        [Display(Name = "تاريخ النهاية هجري")]
        public string EndDateH { get; set; }

        [Display(Name = "فعال")]
        public Boolean Active { get; set; }
         

        [Display(Name = "CreationDate")]
        public DateTime CreationDate { get; set; }

        [StringLength(50)]
        [Display(Name = "CreatedBy")]
        public string CreatedBy { get; set; }

        [Display(Name = "ModifiedDate")]
        public DateTime ModifiedDate { get; set; }

        [StringLength(50)]
        [Display(Name = "ModifiedBy")]
        public string ModifiedBy { get; set; }


        public Warehouses Warehouse { get; set; }
        public WarehouseOfficialTypes WarehouseOfficialType { get; set; }
    }
}
