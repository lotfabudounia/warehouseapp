using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PgdPlatformSystems.Areas.Stock.Models
{
    public class Allforms
    {
        public int RequestID { get; set; }
        public string NationalId { get; set; }
        public string Name { get; set; } 
        public string Type { get; set; }
        public DateTime CreationDate { get; set; }
        public string StatusName { get; set; }
        public string URl { get; set; }
        public int StatusID { get; set; }
        public int NovementTypeID { get; set; }
        public int WarehouseID { get; set; }
        public string WarehouseName { get; set; }
        public int ToWarehouseID { get; set; }
        public string ToWarehouseName { get; set; } 
    }
}
