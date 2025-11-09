using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Services
{
    public class SHAMELForm7
    {

        [Display(Name = "التاريخ")]
        public string DocumentDate { get; set; }

        [Display(Name = "الجهة")]
        public string Entity { get; set; }

        [Display(Name = "رقم الجهة")]
        public string EntityCode { get; set; }

        [Display(Name = "صنف مستهلك")]
        public Boolean IsConsumed { get; set; }

        [Display(Name = "صنف مستديم")]
        public Boolean IsPermanent { get; set; }

        [Display(Name = "الصنف ")]
        public int ItemId { get; set; }

        [Display(Name = "نوع الصنف")]
        public string ItemName { get; set; }

        [Display(Name = "الرقم الخاص")]
        public string MainDocumentNumber { get; set; }

        [Display(Name = "ملاحظات")]
        public string Note { get; set; }

        [Display(Name = "Recordkey")]
        public int Recordkey { get; set; }

        [Display(Name = "الجهة المنصرف لها")]
        public string RequestingEntity { get; set; }

        [Display(Name = "الكمية المطلوبة")]
        public int RequiredQuantity { get; set; }

        [Display(Name = "الكمية المصروفة")]
        public int SpentQuantity { get; set; }

        [Display(Name = "مجموع القيمة")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "الوحدة")]
        public int UnitId { get; set; }

        [Display(Name = "سعر الوحدة")]
        public decimal UnitPrice { get; set; }

        [Display(Name = "إدارة المستودعات")]
        public string WarehouseDepartment { get; set; }

        [Display(Name = "المستودع")]
        public int WarehouseId { get; set; }

        [Display(Name = "السنة المالية")]
        public string Year { get; set; }

        [Display(Name = "الاسم (مدير الإدارة الطالبة)")]
        public string ApprovalDepartmentDirectorName { get; set; }
         
        [Display(Name = "التاريخ (مدير الإدارة الطالبة)")]
        public string ApprovalDepartmentDirectorDateAction { get; set; }

        [Display(Name = "التوقيع (مدير الإدارة الطالبة)")]
        public string ApprovalDepartmentDirectorSignature { get; set; }
         
        [Display(Name = "الاسم (إدارة المستودعات)")]
        public string ApprovalChiefName { get; set; }

        [Display(Name = "التوقيع (إدارة المستودعات)")]
        public string ApprovalChiefSignature { get; set; }
         
        [Display(Name = "التاريخ (إدارة المستودعات)")]
        public string ApprovalChiefDateAction { get; set; }

        [Display(Name = "الاسم (امين مستودع /مأمور العهدة)")]
        public string ApprovalWardenName { get; set; }
         
        [Display(Name = "التوقيع (امين مستودع /مأمور العهدة)")]
        public string ApprovalWardenSignature { get; set; }

        [Display(Name = "التاريخ (امين مستودع /مأمور العهدة)")]
        public string ApprovalWardenDateAction { get; set; }
         
        [Display(Name = "الاسم (المستلم)")]
        public string ApprovalReceiverName { get; set; }

        [Display(Name = "التوقيع (المستلم)")]
        public string ApprovalReceiverSignature { get; set; }

        [Display(Name = "التاريخ (المستلم)")]
        public string ApprovalReceiverDateAction { get; set; }

        [Display(Name = "الاسم (صاحب الصلاحية)")]
        public string ApprovalAuthorizedPerson { get; set; }

        [Display(Name = "التوقيع (صاحب الصلاحية)")]
        public string ApprovalAuthorizedSignature { get; set; } 
    }
}
