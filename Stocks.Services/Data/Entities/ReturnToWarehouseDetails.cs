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
    public class ReturnToWarehouseDetails
    {
        [Key]
        public int ID { get; set; }

        [ForeignKey("Custdys")]
        [Display(Name = "العهدة")]
        public int CustdyID { get; set; }

        [ForeignKey("ReturnToWarehouse")]
        public int ReturnToWarehouseID { get; set; }
         
        [Display(Name = "ملاحظات")]
        public string Notes { get; set; }

        [Display(Name = "جرد المستودع")]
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

        public ReturnToWarehouse ReturnToWarehouse { get; set; }
        public Custdy Custdys { get; set; } 
    }
}
