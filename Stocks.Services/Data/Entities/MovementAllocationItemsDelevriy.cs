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
    public class MovementAllocationItemsDelevriy
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "طلب التوريد")]
        [ForeignKey("Movment")]
        public int MovementID { get; set; }

        [Required]
        [Display(Name = "صنف التوريد")]
        [ForeignKey("MovementsItem")]
        public int MovementItemsID { get; set; }
          
        [Required]
        [Display(Name = "طلب التوزيع")]
        [ForeignKey("MovementAllocationItem")]
        public int MovementAllocationItemsID { get; set; }

        [Required]
        [Display(Name = "السائق")]
        [ForeignKey("Driver")]
        public int DriverID { get; set; }

        [Required]
        [Display(Name = "المنطقة")]
        [ForeignKey("Region")]
        public int RegionID { get; set; }

        [Required]
        [Display(Name = "الكمية")] 
        public long Quantities { get; set; }
         
        [Display(Name = "الكمية")]
        public long QuantitiesCheck { get; set; }

        [NotMapped]
        [Display(Name = "الكمية الموزعه")]
        public long TotalQuantityMovementUnit { get { return MovementsItem.QuantityforMovementUnit * Quantities; } }


        [Required]
        [Display(Name = "المستودع")]
        [ForeignKey("Warehouse")]
        public long WarehouseID { get; set; }

        [Required]
        [Display(Name = "الحالة")]
        [ForeignKey("StatusDelevriys")]
        public int StatuseID { get; set; }

        [Required]
        [Display(Name = "التوصيل من تاريخ")]
        public DateTime StartDateDelevriyG { get; set; }

        [Display(Name = "التوصيل من تاريخ هجري")]
        public string StartDateDelevriyH { get; set; }

        [NotMapped]
        [Display(Name = "موعد التوصيل")]
        public string StartDateDelevriy { get; set; }

        [Required]
        [Display(Name = "التوصيل إلى تاريخ")]
        public DateTime EndDateDelevriyG { get; set; }

        [Display(Name = "التوصيل إلى تاريخ هجري")]
        public string EndDateDelevriyH { get; set; }

        [NotMapped]
        [Display(Name = "التوصيل إلى تاريخ هجري")]
        public string EndDateDelevriy { get; set; }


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


        public Movments Movment { get; set; } 
        public MovementsItems MovementsItem { get; set; } 
        public MovementAllocationItems MovementAllocationItem { get; set; }
        public StatusDelevriy StatusDelevriys { get; set; }
        public Regions Region { get; set; }
        public Warehouses Warehouse { get; set; }
        public Drivers Driver { get; set; }

    }
}
