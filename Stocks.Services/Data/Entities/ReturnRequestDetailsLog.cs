using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class ReturnRequestDetailsLog
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("ReturnRequestDetails")]
        [Display(Name = "رقم الحركة")]
        public int ReturnRequestDetailsID { get; set; }

        [Display(Name = "الحالة")]
        public int StatusID { get; set; }

        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }
        public int MaintenanceStatussId { get; set; }
        public long ApproximatePrice { get; set; }
        public long RepairCost { get; set; }
        public string RepairDescription { get; set; }
        public long ShelfLife { get; set; }
        public string TechnicalSpecialistNationalId { get; set; }


        [Display(Name = "تاريخ")]
        public DateTime CreateDate { get; set; }


        public ReturnRequestDetails ReturnRequestDetails { get; set; }
    }
}
