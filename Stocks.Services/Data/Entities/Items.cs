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
    //الأصناف
    public class Items
    {
        [Key]
        public long ItemID { get; set; }

        [Required]
        [Display(Name = "الرمز")]
        public string Code { get; set; }

        

        [StringLength(250)]
        [Required]
        [Display(Name = "إسم الصنف")]
        public string Name { get; set; }

        [StringLength(500)]
        [Display(Name = "وصف الصنف")]
        public string Description { get; set; }
         
        [Display(Name = "صورة الصنف")]
        public string ImageItems { get; set; }

        [NotMapped]
        [Display(Name = "Upload File")]
        public IFormFile ImageFile { get; set; }

        [Required]
        [ForeignKey("ItemsGroup")]
        [Display(Name = "المجموعة")]
        public int GroupId { get; set; }

        [Required]
        [ForeignKey("ItemsType")]
        [Display(Name = "نوع الإستهلاك")]
        public int TypeId { get; set; }
          
        [ForeignKey("Mensuration")]
        [Display(Name = "وحدة التوريد")]
        public int MensurationMovementID { get; set; }

        [Required]
        [ForeignKey("Mensuration2")]
        [Display(Name = "وحدة الصرف")]
        public int MensurationRequestsID { get; set; }
         
        [Display(Name = "الصنف الأب")]
        public int PrntID { get; set; }

        [Required]
        [ForeignKey("CustodyOn")]
        [Display(Name = "عهدة")] 
        public int CustdysByid { get; set; }

        [Display(Name = "وحدة الاستلام الافتراضيه")]
        public int VirtualReceivingUnitId { get; set; }
         
        [Display(Name = "وحدة الصرف الافتراضيه")]
        public int VirtualExchangeUnitId { get; set; } 

        [Display(Name = "عهدة")]
        public bool Custody { get; set; }

        [Display(Name = "فعال")]
        public bool IsActive { get; set; }

        [Display(Name = "الحد الأعلى لكل المستودعات")]
        public long Maximum { get; set; }

        [Display(Name = "الحد الأدنى لكل المستودعات")]
        public long Minimum { get; set; }

        [Display(Name = "الحد الأعلى للمستودع الواحد")]
        public long MaximumOneWarehouse { get; set; }

        [Display(Name = "الحد الأدنى للمستودع الواحد")]
        public long MinimumOneWarehouse { get; set; }

        [Display(Name = "الحد الأدنى لإعادة طلب التوريد لكل المستودعات")]
        public long MinimumAllWarehouseSupply { get; set; }

        [Display(Name = "الحد الأدنى لإعادة طلب التوريد للمستودع الواحد")]
        public long MinimumOneWarehouseSupply { get; set; }

        [Display(Name = "الجهة المسؤولة")]
        public int STP_ST_ID { get; set; }

        [Display(Name = "العمر الإفتراضي للصنف")]
        public int DefaultDuration { get; set; }

        [NotMapped]
        public Boolean FalgSHAMEL { get; set; }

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

        [NotMapped]
        public string Paging { get; set; }

        [NotMapped]
        [Display(Name = "Upload File")]
        public string ImageQRCodeItem { get; set; }


        public ItemsGroups ItemsGroup { get; set; }
        public ItemsTypes ItemsType { get; set; }
        public Mensurations Mensuration { get; set; }
        public Mensurations Mensuration2 { get; set; }
        public CustodyOn CustodyOn { get; set; }

        public ICollection<ItemQuantities> ItemQuantities { get; set; }


    }
}
