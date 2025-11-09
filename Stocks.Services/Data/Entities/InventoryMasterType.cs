using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class InventoryMasterType
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "نوع الجرد")]
        public string Name { get; set; }
    }
}
