using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Stocks.Services.Data.Entities
{
    public class Custdy
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "الإدارة")]
        public int DepartmentID { get; set; }

        [Display(Name = "الإدارة الموردة")]
        public int SupplyDepartmentId { get; set; }

        [Display(Name = "طريقة التوريد")]
        public int MovementSupplyTypeID { get; set; }

        [StringLength(500)]
        [Display(Name = "وصف الصنف")]
        public string Description { get; set; }

        [Display(Name = "المستفيد من الطلب")]
        public int RequestBeneficiaryID { get; set; }

        [Display(Name = "باركود")]
        public string BarCode { get; set; }

        [StringLength(500)]
        [Display(Name = "رقم تسلسلي داخلي")]
        public string BarCodeInternal { get; set; }

        [Display(Name = "الباركود الداخلي")]
        public string InternalCode { get; set; }

        [ForeignKey("CustdyBy")]
        [Display(Name = "عهدة عن طريق")]
        public int CustdyById { get; set; }

        [Required]
        [ForeignKey("ItemStatus")]
        [Display(Name = "حالة الصنف")]
        public int ItemStatusID { get; set; }

        [Display(Name = "رقم العملية")]
        public long TransactionID { get; set; }

        [Display(Name = "رقم المستودع")]
        public long? WarehouseID { get; set; }

        [Display(Name = "الجهة المحجوزة لها")]
        public int ToRegionID { get; set; }

        [Display(Name = "السنة المالية")]
        public string FiscalYear { get; set; }

        [Display(Name = "محجوزة")]
        public Boolean IsReserved { get; set; }

        [ForeignKey("Item")]
        [Display(Name = "الصنف")]
        public long ItemID { get; set; }

        [Required]
        [Display(Name = "السعر الإفرادي")]
        public Decimal Price { get; set; }

        [Display(Name = "السعر الإفرادي")]
        public int TaxValue { get; set; }

        [Display(Name = "الكمية")]
        public long Quantity { get; set; }

        [Display(Name = "فعال")]
        public Boolean Active { get; set; }

        [Display(Name = "تاريخ العهدة")]
        public DateTime StartDate { get; set; }

        [Display(Name = "تاريخ نهاية العهدة")]
        public DateTime EndDate { get; set; }

        [Display(Name = "محجوز للصرف")]
        public Boolean ReservedForExchange { get; set; }


        [ForeignKey("Vehicle")]
        [Display(Name = "الرقم الخاص لجدول المركبات")]
        public int? VehiclesTableID { get; set; }

        [Display(Name = "الرقم الخاص لجدول طلبات المركبات")]
        public long VehicleRequestDetailsID { get; set; }

        [Display(Name = "هل العهدة عبارة عن مركبة")]
        public bool IsVehicles { get; set; }

        [Display(Name = "حجز المركبة للصرف")]
        public bool BookVehicles { get; set; }

        [NotMapped]
        public bool WarehouseSelected { get; set; }

        [NotMapped]
        [Display(Name = "Upload File")]
        public string ImageQRCode { get; set; }

        [Display(Name = "رقم طلب صرف الصنف")]
        public int ResForExchRequestDetailID { get; set; }

        [Display(Name = "رقم طلب الصرف الأساسي")]
        public int ResForExchRequestMasterID { get; set; }

        [Display(Name = "رقم جدول الكميات")]
        public int? ItemsQuantitiesID { get; set; }

        [Display(Name = "رقم طلب الصنف الخاص بتفاصيل التوريد")]
        public int MovementsItemsID { get; set; }

        [Display(Name = "الرقم التسلسلي")]
        public string SerialNumber { get; set; }

        [Display(Name = "أرقام السمات")]
        public string AttributeIds { get; set; }

        [Display(Name = "السمات")]
        public string AttributeNames { get; set; }

        [Display(Name = "إرجاع  أو حجز لنقل الرجيع لمستودع نظامي")]
        public int FlagReturn { get; set; }

        [Display(Name = "حجز للبيع أو الهبة")]
        public int FlagForSell { get; set; }

        [Display(Name = "تم الحجز بواسطة")]
        public string BookForSaleByNationalID { get; set; }

        [Display(Name = "رقم الخاص من جدول بيانات البيع الأساسي")]
        public long SellReferenceMasterID { get; set; }

        [Display(Name = "سبب الإرجاع")]
        public int ReasonsReturnID { get; set; }

        [NotMapped]
        public string ReasonsReturnName { get; set; }

        [Display(Name = "حجز لنقل عهدة")]
        public int FlagTransfer { get; set; }

        [Display(Name = "سبب نقل العهدة")]
        public int ReasonsTransferID { get; set; }

        [NotMapped]
        public string ReasonsTransferName { get; set; }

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

        [NotMapped]
        public string FullName { get; set; }

        [NotMapped]
        public string DrpartmentName { get; set; }

        [NotMapped]
        public string WarehouseName { get; set; }

        public Items Item { get; set; }
        public CustdysBy CustdyBy { get; set; }

        public ItemsStatus ItemStatus { get; set; }

        public Vehicles Vehicle { get; set; }


    }
}
