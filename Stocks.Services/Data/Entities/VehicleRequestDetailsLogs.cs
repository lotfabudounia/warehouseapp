using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class VehicleRequestDetailsLogs
    {
        [Key]
        public long Id { get; set; }
         
        public long VehicleRequestDetailsId { get; set; }
        public long OldQuantity { get; set; }
        public long NewQuantity { get; set; }
        public long VehicleRequestStatusId { get; set; }
        public string Note { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
