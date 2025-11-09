using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    //المستودعات
    public class Warehouses
    {
        [Key]
        public long WarehouseID { get; set; }

        [Required]
        [Display(Name = "إسم المستودع")]
        public string WarehouseName { get; set; }

        [StringLength(250)] 
        [Display(Name = "الوصف")]
        public string Description { get; set; }
        
        [Required]
        [ForeignKey("WarehousesCategory")]
        [Display(Name = "فئة المستودع")]
        public long WarehousesCategoryID { get; set; }

        [Display(Name = "آليات")]
        public bool Mechanisms { get; set; }

        [Required]
        [Display(Name = "قيادة القوات")]
        public bool InMain { get; set; }

        [Required] 
        [Display(Name = "الجهة")]
        public int Stp_ST_ID { get; set; }

        [NotMapped]
        [Display(Name = "إسم الجهة")]
        public string Stp_ST_Name { get; set; }

        [Required]
        [Display(Name = "المنطقة")]
        public int HR_MJR_ST_ID { get; set; }

        [NotMapped]
        [Display(Name = "إسم المنطقة")]
        public string HR_MJR_ST_Name { get; set; }

        [Required]
        [ForeignKey("City")]
        [Display(Name = "المدينة")]
        public int CityID { get; set; }

        [Display(Name = "السجن")]
        public int PRISN_ID { get; set; }

        [NotMapped]
        [Display(Name = "إسم السجن")]
        public string PRISN_Name { get; set; }

        [NotMapped]
        public Boolean FalgSHAMEL { get; set; }

        [Display(Name = "فعال")]
        public bool IsActive { get; set; }

        [Required]
        [ForeignKey("WarehouseNature")]
        [Display(Name = "طبيعة المستودع")]
        public long WarehouseNatureID { get; set; }

        [StringLength(250)]
        [Display(Name = "ملاحظات")]
        public string Note { get; set; }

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


        public City City { get; set; }
        public WarehousesCategorys WarehousesCategory { get; set; }
        public WarehouseNatures WarehouseNature { get; set; }

        // الربط بالإدارة
        [Required]
        [ForeignKey("SupplyDepartment")]
        [Display(Name = "الإدارةالمسؤولة")]
        public int SupplyDepartmentID { get; set; } = 1;

        public SupplyDepartments SupplyDepartment { get; set; } // Navigation property

    }
}
