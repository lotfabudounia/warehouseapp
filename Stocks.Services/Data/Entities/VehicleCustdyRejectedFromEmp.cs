using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    //جدول يخص المركبات التي تم ترشيحها لصاحب الطلب ولكن تم رفضها من قبله
    public class VehicleCustdyRejectedFromEmp
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("Custdy")]
        [Display(Name = "العهدة")]
        public int CustdyId { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; } 

        public Custdy Custdy { get; set; }
    }
}
