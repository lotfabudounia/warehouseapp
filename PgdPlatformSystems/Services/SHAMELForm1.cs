using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Services
{
    public class SHAMELForm1
    {  
        [Display(Name = "مستند")]
        public string Document { get; set; }
        [Display(Name = "تاريخ المستند")]
        public string DocumentDate { get; set; }
        [Display(Name = "رقم المستند")]
        public string DocumentNumber { get; set; }
        [Display(Name = "الجهة")]
        public string Entity { get; set; }
        [Display(Name = "رقم الصنف")]
        public int ItemId { get; set; }
        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }
        [Display(Name = "الرقم الخاص")]
        public string MainDocumentNumber { get; set; }
        [Display(Name = "ملاحظات")]
        public string Note { get; set; }
        [Display(Name = "السعر")]
        public Decimal Price { get; set; }
        [Display(Name = "الكية")]
        public int Quantity { get; set; }
        [Display(Name = "تاريخ الاستلام")]
        public string ReceivedDate { get; set; }
        [Display(Name = "Recordkey")]
        public int Recordkey { get; set; }
        [Display(Name = "المورد ")]
        public string Source { get; set; }
        [Display(Name = "الوحده")]
        public int UnitId { get; set; }
        [Display(Name = "المستودع")]
        public int WarehouseId { get; set; }
        [Display(Name = "الاسم (المسلم)")]
        public string ApprovalDeliveryManName { get; set; }
        [Display(Name = "التوقيع (المسلم)")]
        public string ApprovalDeliveryManSignature { get; set; }
        [Display(Name = "التاريخ (المسلم)")]
        public string ApprovalDeliveryManDateAction { get; set; }
        [Display(Name = "الاسم (المستلم)")]
        public string ApprovalReceiverName { get; set; }
        [Display(Name = "التوقيع (المستلم)")]
        public string ApprovalReceiverSignature { get; set; }
        [Display(Name = "التاريخ (المستلم)")]
        public string ApprovalReceiverDateAction { get; set; }
        [Display(Name = "الاسم (مدير إدارة المستودعات)")]
        public string ApprovalManagerName { get; set; }
        [Display(Name = "التوقيع (مدير إدارة المستودعات)")]
        public string ApprovalManagerSignature { get; set; }
        [Display(Name = "التاريخ (مدير إدارة المستودعات)")]
        public string ApprovalManagerDateAction { get; set; } 
    }
}
