using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class MovementSupplyType
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "نوع التوريد")]
        public string Name { get; set; }
    }
}
