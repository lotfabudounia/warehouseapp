using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class SellReferenceMasterss
    {
        [Key]
        public long ID { get; set; }

        [Display(Name = "بداية عرض الأصناف")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public DateTime StartDateG { get; set; }

        [Display(Name = "بداية عرض الأصناف هجري")]
        public string StartDateH { get; set; }

        [NotMapped]
        public string StartDate { get; set; }

        [Display(Name = "نهاية عرض الأصناف")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public DateTime EndDateG { get; set; }

        [Display(Name = "نهاية عرض الأصناف هجري")]
        public string EndDateH { get; set; }

        [NotMapped] 
        public string EndDate { get; set; }

        [Display(Name = "ملف موافقة الديوان العام للمحاسبة")]
        public string FileApprovedOfDewan { get; set; }

        [NotMapped]
        [Display(Name = "Upload File")]
        public IFormFile ImageFile { get; set; }

        [Display(Name = "المنطقة")]
        public string AreaName { get; set; }

        [Display(Name = "إسم المسؤول")]
        public string ManagerName { get; set; }

        [Display(Name = "جوال المسؤول")]
        public string ManagerMobail { get; set; }

        [Display(Name = "ايميل المسؤول")]
        public string ManagerEmail { get; set; }

        [Display(Name = "الكمية")]
        public int Quantity { get; set; }

        [Display(Name = "ملاحظات")]
        public string Note { get; set; }

        [ForeignKey("Warehouses")]
        [Display(Name = "من المستودع")]
        public long FromWarehousesID { get; set; }

        [ForeignKey("Items")]
        [Display(Name = "الصنف")]
        public long ItemID { get; set; }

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

        public Warehouses Warehouses { get; set; }
        public Items Items { get; set; }
    }
}
