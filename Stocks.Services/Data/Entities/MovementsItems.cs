using Microsoft.AspNetCore.Http;
using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class MovementsItems
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [ForeignKey("Movement")]
        [Display(Name = "طلب التوريد")]
        public int MovementId { get; set; }

        [Required]
        [Display(Name = "باركود")]
        public string BarCode { get; set; }

        [Display(Name = "الباركود الداخلي")]
        public string InternalCode { get; set; }

        [Display(Name = "الصنف عبارة عن مركبة")]
        public bool IsVehicles { get; set; }

        [Display(Name = "باركود المورد")]
        public string CompanyBarCode { get; set; }
         
        [Display(Name = "الوصف")] 
        public string Description { get; set; }

        [Required]
        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemId { get; set; }

        [Required]
        [Display(Name = "وحدة التوريد")]
        //[ForeignKey("Mensuration")]
        public int MensurationMovementID { get; set; }

        [Required]
        [Display(Name = "وحدة الصرف")]
        //[ForeignKey("Mensuration2")]
        public int MensurationRequestsID { get; set; }

        [Required]
        [Display(Name = "كمية الصرف بالنسبة لوحدة التوريد")]
        public long QuantityforMovementUnit { get; set; }

        [NotMapped]
        [Display(Name = "الكمية الموزعه")]
        public string TotalQuantityMovementUnit { get { return StringExtensions.ConvertNumerals((QuantityforMovementUnit * SuppliedQuantity).ToString(), CultureInfo.GetCultureInfo("ar-SA")); } }
         

        [Required]
        [Display(Name = "الكمية")]
        public long Quantity { get; set; }

        [Required]
        [Display(Name = "الكمية للدفعة الجديدة")]
        public long Quantitybatches { get; set; }

        [Required]
        [Display(Name = "مجموع الكمية الموردة")]
        public long QuantitybatchesTotal { get; set; }

        [Required]
        [Display(Name = "الكمية الموردة")]
        public long SuppliedQuantity { get; set; }

        [NotMapped]
        public long QuantityAllApproved { get; set; }

        [NotMapped]
        public int VehicleCarID { get; set; }

        [NotMapped]
        public int HaveVehicle { get; set; }

        [NotMapped]
        public int YearsID { get; set; }

        [NotMapped]
        public int VehicleCarCompanyId { get; set; } 

        [Display(Name = "السعر الإفرادي")]
        public Decimal Price { get; set; }

        [Display(Name = "نسبة الضريبة")]
        public int TaxValue { get; set; }

        [NotMapped]
        public Decimal TaxPrice { get; set; }

        [NotMapped]
        public string TaxPriceAr { get; set; }

        [NotMapped]
        public string Terms { get; set; }

        [Display(Name = "هل يوجد تاريخ إنتاج وإنتهاء")]
        public Boolean HaveReleaseAndExpiryDate { get; set; }

        [Display(Name = "تاريخ الإنتاج ميلادي")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd}", ApplyFormatInEditMode = true)]
        public DateTime ReleaseDateG { get; set; }
          
        [Display(Name = "تاريخ الإنتهاء ميلادي")]
        public DateTime ExpiryDateG { get; set; }
          
        [Display(Name = "هل يوجد تاريخ ضمان")]
        public Boolean HaveWarrantDate { get; set; }


        [Display(Name = "دفعة من صنف")]
        public Boolean Isbatches { get; set; }

        [Display(Name = "تاريخ الضمان ميلادي")]
        public DateTime WarrantyDateG { get; set; }

        [Display(Name = "الجهة المسؤولة عن الضمان")]
        public string WarrantyName { get; set; }

        [Display(Name = "صورة الضمان")]
        public string ImageItems { get; set; }

        [NotMapped]
        [Display(Name = "Upload File")]
        public IFormFile ImageFile { get; set; }

        [Display(Name = "أصناف موزعة / غير موزعة")]
        public Boolean IsDistributed { get; set; }

        [Display(Name = "وجود رقم تسلسلي للصنف")]
        public Boolean IsSerialNumber { get; set; }

        [Display(Name = "أرقام السمات")]
        public string AttributeIds { get; set; }

        [Display(Name = "السمات")]
        public string AttributeNames { get; set; }
          
        [NotMapped] 
        public int CountSerialNumber { get; set; }

        [NotMapped]
        public Decimal TotalPrice { get; set; }

        [NotMapped]
        public string TotalPriceAr { get; set; }

        //[NotMapped]
        //public string TotalPriceAr { get { return StringExtensions.ConvertNumerals((Price * SuppliedQuantity).ToString(), CultureInfo.GetCultureInfo("ar-SA")); } }


        [NotMapped]
        public string QuantityAR { get { return StringExtensions.ConvertNumerals(Quantity.ToString(), CultureInfo.GetCultureInfo("ar-SA")); }}

        [NotMapped]
        public string SuppliedQuantityAR { get { return StringExtensions.ConvertNumerals(SuppliedQuantity.ToString(), CultureInfo.GetCultureInfo("ar-SA")); } } 

        [NotMapped]
        public string Pricear { get { return StringExtensions.ConvertNumerals(Price.ToString(), CultureInfo.GetCultureInfo("ar-SA")); } }

        [Display(Name = "ملاحظات")]
        public string Note { get; set; }

        [NotMapped]
        [Display(Name = "كمية لم تم توزيعها")]
        public long QuantitieRemainder { get; set; }
         
        [NotMapped]
        [Display(Name = "الكمية الموزعه")]
        public long QuantitieTotal { get; set; }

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


        public Movments Movement { get; set; } 
        public Items Item { get; set; }
        //public Mensurations Mensuration { get; set; }
        //public Mensurations Mensuration2 { get; set; }
        //public ItemDescription ItemDescription { get; set; }
    }
}
