using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class WarehouseExchangeOfficer
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "المستودع")]
        [ForeignKey("Warehouses")]
        public long WarehousesId { get; set; }

        [Display(Name = "مسؤول عن إدارة")]
        [ForeignKey("SupplyDepartments")]
        public int SupplyDepartmentId { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "فعال")]
        public Boolean Active { get; set; }

        [NotMapped]
        [Display(Name = "الاسم")]
        public string FullName { get; set; }
        [NotMapped]
        [Display(Name = "الرتبة")]
        public string LevelName { get; set; }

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


        public virtual Warehouses Warehouses { get; set; }
        public virtual SupplyDepartments SupplyDepartments { get; set; }
    }
}
