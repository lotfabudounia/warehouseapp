using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class OpeningBalance
    {
        [Key]
        public long ID { get; set; }
         
        [Required]
        [ForeignKey("Warehouse")]
        [Display(Name = "المستودع")]
        public long WarehouseId { get; set; }

        [Required]
        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemId { get; set; }

        [Required]
        [ForeignKey("Mensuration")]
        [Display(Name = "الوحدة")]
        public int MensurationID { get; set; }

        [Required]
        [Display(Name = "باركود الصنف")]
        public string BarCode { get; set; }

        [Display(Name = "الباركود الداخلي")]
        public string InternalCode { get; set; }

        [Required]
        [Display(Name = "الكمية")]
        public long Quantity { get; set; }
         
        [Required] 
        [Display(Name = "قيمة السمة")]
        public string AttributeValueID { get; set; }

        [Required]
        [Display(Name = "السمات")]
        public string AttributeValueName { get; set; }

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

        [Display(Name = "IsArchived")]
        public bool IsArchived { get; set; } = false;

        [Display(Name = "ArchivedBy")]
        public string? ArchivedBy { get; set; }

        [Display(Name = "ArchivedDate")]
        public DateTime? ArchivedDate { get; set; }

        [NotMapped]
        [Display(Name = "Upload File")]
        public string ImageQRCode { get; set; }

        [NotMapped]
        [Display(Name = "EmpName")]
        public string EmpName { get; set; }

        [NotMapped]
        [Display(Name = "كمية العهد الحالية")]
        public int QuanCustdy { get; set; }

        [NotMapped]
        [Display(Name = "كمية العهد المرتبطة بالإدخال")]
        public int QuanCustdyByOpemID { get; set; }

        [NotMapped]
        [Display(Name = "كمية التي صرفت و مرتبطة بالإدخال")]
        public int QuanNotActiveCustdyByOpemID { get; set; }


        [NotMapped]
        [Display(Name = "الكمية المحجوزة")]
        public int QuanBookFromCustdyByOpemID { get; set; }


        public Warehouses Warehouse { get; set; }
        public Items Item { get; set; }
        public Mensurations Mensuration { get; set; }
         

    }
}
