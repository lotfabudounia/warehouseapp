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
    public class Movments
    {
        [Key]
        public int ID { get; set; }

        
        [StringLength(500)]
        [Display(Name = "وصف طلب التوريد")]
        public string Description { get; set; }

        [StringLength(500)]
        [Display(Name = "سبب الرفض")]
        public string ReasonReject { get; set; }

        [Display(Name = "توريد مركبات")]
        public bool IsVehicles { get; set; }

        [Required]
        [ForeignKey("MovementType")]
        [Display(Name = "نوع الحركة")]
        public int MovementTypeId { get; set; }

        [Required]
        [ForeignKey("MovementStatus")]
        [Display(Name = "حالة الحركة")]
        public int MovementStatusId { get; set; }
         
        [ForeignKey("SupplyDepartment")]
        [Display(Name = "الإدارة المسؤولة عن التوريد")]
        public int SupplyDepartmentId { get; set; }
         
        [Display(Name = "إرفاق ملف")]
        public string UploadAttach { get; set; }

        [Required]
        [ForeignKey("Warehouse")]
        [Display(Name = "ساحة الإستلام")]
        public long WarehouseId { get; set; }


        [NotMapped]
        [Display(Name = "المستودع المورد إليه")]
        public string NameOfOwner { get; set; }

        [NotMapped]
        [Display(Name = "المستودع المورد إليه")]
        public string WarehouseName2 { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ جرد الأصناف من أمين المستودع")]
        public string ReceiptWarehouseKeeperDate { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ جرد الأصناف من مأمور ساحة الإستلام")]
        public string ReceiptWarehouseMamourSahaDate { get; set; }

        [NotMapped]
        [Display(Name = "إستلام مدير المستودع")]
        public string ReceiptWarehouseManagerDate { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ إستلام التركيب المباشر")]
        public string ReceiptDirectMovementDate { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ إستلام العضو الفني")]
        public string InstallationTechnicaleDate { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ قبول الرئيس المسؤول")]
        public string InstallationMngDate { get; set; }

        [NotMapped]
        [Display(Name = "تاريخ قبول مدير العضو الفني")]
        public string MngTechnicaleDate { get; set; }

        [Display(Name = "المستودع")]
        public long WarehouseId2 { get; set; }
        
        [Display(Name = "نسبة الضريبة")]
        public int TaxValue { get; set; }

        [Required]
        [Display(Name = "المدة بالشهر")]
        public int Duration { get; set; }

        [Required]
        [Display(Name = "موعد التوريد ميلادي")]
        public DateTime DeliveryDateG { get; set; }
         
        [Display(Name = "موعد التوريد هجري")]
        public string DeliveryDateH { get; set; }


        [ForeignKey("HoursTable")]
        [Display(Name = "من الساعة")]
        public Nullable<int> FromHourID { get; set; }

        [ForeignKey("HoursTable2")]
        [Display(Name = "إلى الساعة")]
        public Nullable<int> ToHourID { get; set; }

        [Display(Name = "أصناف موزعة / غير موزعة")]
        public Boolean IsDistributed { get; set; }

        [Display(Name = "توريد على دفعات")]
        public Boolean Isbatches { get; set; }

        [NotMapped]
        [Display(Name = "موعد التوريد")]
        public string DeliveryDate { get; set; }

        [NotMapped]
        [Display(Name = "الاسم")]
        public string EmpName { get; set; }

        [NotMapped]
        [Display(Name = "الرتبة")]
        public string LevelName { get; set; }

        [NotMapped]
        [Display(Name = "رقم الجوال")]
        public string Mobail { get; set; }
          
        [NotMapped]
        [Display(Name = "الإيميل")]
        public string Email { get; set; }
         
        [Required]
        [Display(Name = "رقم التعميد")]
        public string ConfermationNo { get; set; }

        [Required]
        [Display(Name = "تاريخ التعميد هجري")]
        public string ConfermationDateH { get; set; }

        [Required]
        [Display(Name = "تاريخ التعميد ميلادي")]
        public DateTime ConfermationDateG { get; set; }


        [NotMapped]
        [Display(Name = "موعد التعميد")]
        public string ConfermationDate { get; set; }

        [Required]
        [Display(Name = "رقم المنافسة")]
        public string TenderNo { get; set; } 

        [Required]
        [Display(Name = "إسم المنافسة")]
        public string TendersName { get; set; }

        [Required] 
        [Display(Name = "الشركة الموردة")]
        public string SupplierName { get; set; }

        [Required]
        [Display(Name = "الإسم")]
        public string DelegateName { get; set; }

        [Required]
        [Display(Name = "رقم الجوال")]
        public string DelegateMobail { get; set; }

        [Required]
        [Display(Name = "رقم الهوية")]
        public string DelegateIDNumber { get; set; }

        
        [Display(Name = "الإيميل")]
        public string DelegateEmail { get; set; }

        
        [Display(Name = "رقم التفويض")]
        public string DelegateNo { get; set; }

        [Required]
        [Display(Name = "ضابط الإتصال")]
        public string CommunicationsOfficerID { get; set; }

        [Display(Name = "السنة المالية")]
        public int FinanceYear { get; set; }

        [NotMapped]
        public string FinanceYearAr { get { return StringExtensions.ConvertNumerals(FinanceYear.ToString(), CultureInfo.GetCultureInfo("ar-SA")); } }


        [Display(Name = "رقم نموذج 1")]
        public string NoForm1 { get; set; }

        [Display(Name = "تاريخ نموذج رقم 1")]
        public DateTime DateForm1 { get; set; }

        [Display(Name = "رقم نموذج 7")]
        public string NoForm7 { get; set; }

        [Display(Name = "تاريخ نموذج رقم 7")]
        public DateTime DateForm7 { get; set; }

        [NotMapped]
        public string DateForm1Ar { get { return StringExtensions.ConvertNumerals(DateForm1.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA")); } }

        [Display(Name = "رقم نموذج 2")]
        public string NoForm2 { get; set; }

        [Display(Name = "تاريخ نموذج رقم 2")]
        public DateTime DateForm2 { get; set; }

        [NotMapped]
        public string DateForm2Ar { get { return StringExtensions.ConvertNumerals(DateForm2.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA")); } }

        [Display(Name = "رقم نموج 6")]
        public string NoForm6 { get; set; }

        [Display(Name = "تاريخ نموذج رقم 6")]
        public DateTime DateForm6 { get; set; }

        [NotMapped]
        public string DateForm6Ar { get { return StringExtensions.ConvertNumerals(DateForm6.ToString("yyyy/MM/dd"), CultureInfo.GetCultureInfo("ar-SA")); } }

        [NotMapped]
        public string TotalPriceForAll { get; set; }


        [ForeignKey("MovementSupplyType")]
        [Display(Name = "نوع التوريد")]
        public int MovementSupplyTypeId { get; set; }

        [Display(Name = "الإدارة")]
        public string InstallationDepartmentID { get; set; }

        [Display(Name = "السجن")]
        public string InstallationPRISN_ID { get; set; }

        [Display(Name = "العضو الفني للتركيب المباشر")]
        public string InstallationTechnicaleNationalID { get; set; }


        [Display(Name = "مدير العضو الفني للتركيب المباشر")]
        public string InstallationManegarTechnicaleNationalID { get; set; }
         
        [Display(Name = "كود التحقق")]
        public string ActivateCode { get; set; } 
        
        [Display(Name = "كود التحقق")]
        public string DelegateActivateCode { get; set; }

        [Display(Name = "مستلم التركيب المباشر")]
        public string InstallationRecipientNationalID { get; set; }

        [Display(Name = "مدير الجهة المستلمة للتركيب المباشر")]
        public string InstallationRecipientMnglID { get; set; }

        [Display(Name = "المبنى")]
        public string InstallationBuilding { get; set; }


        [Display(Name = "ملاحظات التركيب")]
        public string InstallationNote { get; set; }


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


        //public Movements Movement { get; set; } 
        public Warehouses Warehouse { get; set; } 
        public MovementsType MovementType { get; set; }
        public MovementsStatus MovementStatus { get; set; }
        public SupplyDepartments SupplyDepartment { get; set; }
        public MovementSupplyType MovementSupplyType { get; set; }

    }
}
