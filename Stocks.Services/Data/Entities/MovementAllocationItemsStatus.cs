using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class MovementAllocationItemsStatus
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "إسم الحالة")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "كود الحالة")]
        public int Code { get; set; }

    }
}
 
