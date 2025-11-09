using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class ReturnToWarehouse
    {
        [Key]
        public int ID { get; set; }
          
        [Required]
        [ForeignKey("Warehouses")]
        [Display(Name = "من المستودع")]
        public long FromWarehousesID { get; set; }

        [Required]
        [ForeignKey("Warehouses2")]
        [Display(Name = "إلى المستودع")]
        public long ToWarehousesID { get; set; }

        [Required]
        [ForeignKey("ReturnToWarehouseStatus")]
        [Display(Name = "حالة الطلب")]
        public int ReturnToWarehouseStatusID { get; set; }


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

        public Warehouses Warehouses { get; set; }
        public Warehouses Warehouses2 { get; set; }
        public ReturnToWarehouseStatus ReturnToWarehouseStatus { get; set; }
    }
}
