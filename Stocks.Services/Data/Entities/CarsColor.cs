using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class CarsColor
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "إسم االلون")]
        public string Name { get; set; }
    }
}
