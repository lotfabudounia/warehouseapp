using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class TotalQuantitiesLogs
    {
        [Key]
        public int ID { get; set; }

        [Required]  
        public int TotalQuantitiesId { get; set; }
         
        public long OldQuantitie { get; set; }
         
        public long NewQuantitie { get; set; }
         
        public DateTime LastDateUpdate { get; set; }

    }
}
