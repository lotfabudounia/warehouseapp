using Microsoft.AspNetCore.Http;
using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class ReturnRequestDetails
    {
        [Key]
        public int ID { get; set; } 

        [ForeignKey("Custdys")]
        [Display(Name = "العهدة")]
        public int CustdyID { get; set; }

        [ForeignKey("ReturnRequestMasters")]
        public int ReturnRequestMastersID { get; set; }

        [ForeignKey("reasonsReturn")]
        [Display(Name = "سبب الإرجاع")]
        public int ReasonReturnID { get; set; }

        [ForeignKey("returnRequestDetailsStatus")]
        [Display(Name = "حالة الطلب")]
        public int StatusID { get; set; }


        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }
         
        [Display(Name = "جرد المستودع")]
        [DefaultValue("false")]
        public bool FlagInventoryWarehouse { get; set; }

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

        [Display(Name = "السعر التقريبي")]
        public long ApproximatePrice { get; set; }
        [Display(Name = "تكلفة الإصلاح")]
        public long RepairCost { get; set; }
        [Display(Name = "وصف الإصلاح")]
        public string RepairDescription { get; set; }
        [Display(Name = "مدة الصلاحية")]
        public long ShelfLife { get; set; }

        [Display(Name = "هوية المختص الفني")]
        public string TechnicalSpecialistNationalId { get; set; }

        [NotMapped]
        [Display(Name = "إسم المختص الفني")]
        public string TechnicalSpecialistName { get; set; }
         
        [Display(Name = "جرد الصيانة")]
        [DefaultValue("false")]
        public bool? FlagInventoryMaintenance { get; set; }

        [Display(Name = "حالة الصيانة")]
        [ForeignKey("MaintenanceDetailsStatus")]
        public int MaintenanceDetailsStatusId { get; set; }

        [Display(Name = "جرد المختص الفني")]
        [DefaultValue("false")]
        public bool? FlagTechnicalSpecialist { get; set; }

        [Display(Name = "تاريخ الإصلاح")]
        public DateTime DateRepairDone { get; set; }

        [Display(Name = "تاريخ الإرسال للمختص الفني")]
        public DateTime DateSendToTechnical { get; set; }

        [Display(Name = "تاريخ رفض مدير الصيانة")]
        public DateTime DateReject { get; set; }

        [Display(Name = "سبب رفض مدير الصيانة")]
        public string RejectReason { get; set; }
         
        public int CustdyId2 { get; set; }

        [Display(Name = "حالة الصنف 1 تم الاتلاف 0 تحت إجراء الإتلاف")]
        public int DestroyDetailsStatusId { get; set; }

        [Display(Name = "حالة الصنف 1 تم البيع 0 تحت إجراء البيع")]
        public int SellDetailsStatusId { get; set; }

        public ReturnRequestMaster ReturnRequestMasters { get; set; }
        public Custdy Custdys { get; set; }
        public ReasonsReturn reasonsReturn { get; set; }
        public ReturnRequestDetailsStatus returnRequestDetailsStatus { get; set; }
        public MaintenanceDetailsStatus MaintenanceDetailsStatus { get; set; }
    }
}
