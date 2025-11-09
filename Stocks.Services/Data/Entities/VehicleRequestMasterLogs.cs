using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class VehicleRequestMasterLogs
    {
        [Key]
        public int Id { get; set; }
         
        public long VehicleRequestMasterId { get; set; }
        public int VehicleRequestMasterStatusId { get; set; }
        public string Note { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; } 
    }
}
