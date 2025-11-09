using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class SupplyDepartments
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "الإدارة")]
        public string Name { get; set; }

        [Display(Name = "كورد الإدارة")]
        public string STP_ST_ID { get; set; }
    }
}
