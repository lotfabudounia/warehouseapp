using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace PgdPlatformSystems.Areas.Stock.Models
{
    public class AllRequests
    {
        public int RequestID { get; set; }
        public string NationalId { get; set; }
        public string Name { get; set; }
        public string WarehouseName { get; set; }
        public string Type { get; set; }
        public DateTime CreationDate { get; set; }
        public string StatusName { get; set; }
        public string MangWarehouseName { get; set; }
        public string SupplyDepartmentsName { get; set; }
        public string URl { get; set; }

        public virtual List<AllRequests> treejs { get; set; }
    }
}
