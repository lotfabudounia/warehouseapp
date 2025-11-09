using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace Stocks.Services.Data.Entities
{
    public class MovementLogs
    {
        [Key]
        public int ID { get; set; } 
          
        [ForeignKey("Movment")]
        [Display(Name = "رقم الحركة")]
        public int MovmentID { get; set; }

        [Display(Name = "الحالة")]
        public int StatusID { get; set; }

        [Display(Name = "سبب الرفض")]
        public string ResonReject { get; set; }

        [Display(Name = "رقم الهوية")]
        public string NationalID { get; set; }

        [Display(Name = "تاريخ")]
        public DateTime CreateDate { get; set; }


        public Movments Movment { get; set; }
    }
}
