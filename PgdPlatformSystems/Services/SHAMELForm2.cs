using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Services
{
    public class SHAMELForm2
    {
        [Display(Name = "الجهة")]
        public string Entity { get; set; }

        [Display(Name = "رقم الجهة")]
        public string EntityCode { get; set; }

        [Display(Name = "رقم الصنف")]
        public int ItemId { get; set; }

        [Display(Name = "اسم الصنف")]
        public string ItemName { get; set; }

        [Display(Name = "الرقم التسلسل")]
        public string MainDocumentNumber { get; set; }

        [Display(Name = "ملاحظات")]
        public string Note  { get; set; }

        [Display(Name = "تاريخ امر الشراء")]
        public string PurchaseOrderDate { get; set; }

        [Display(Name = "رقم امر الشراء")]
        public string PurchaseOrderId { get; set; }

        [Display(Name = "الكمية")]
        public int Quantity { get; set; }

        [Display(Name = "تاريخ إشعار استلام مؤقت")]
        public string ReceiveNoticeDate { get; set; }

        [Display(Name = "رقم إشعار استلام")]
        public string ReceiveNoticeId { get; set; }

        [Display(Name = "تاريخ الاستلام")]
        public string ReceivingDate { get; set; }

        [Display(Name = "Recordkey")]
        public int Recordkey { get; set; }

        [Display(Name = "تاريخ المعاينة")]
        public string ReviewDate { get; set; }

        [Display(Name = "رقم محضر المعاينة")]
        public string ReviewId { get; set; }

        [Display(Name = "تاريخ وثيقة الشحن ")]
        public string ShipDate { get; set; }

        [Display(Name = "رقم وثيقة الشحن")]
        public string ShipId { get; set; }

        [Display(Name = "المورد")]
        public string Supplier { get; set; }

        [Display(Name = "مجموع الكمية")]
        public Decimal TotalAmount { get; set; }

        [Display(Name = "رقم الوحدة")]
        public int UnitId { get; set; }

        [Display(Name = "السعر الوحدة")]
        public Decimal UnitPrice { get; set; }

        [Display(Name = "المستودع")]
        public int WarehouseId { get; set; }

        [Display(Name = "السنة")]
        public string Year { get; set; }
          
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
