using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Stocks.Services.Data.Entities
{
    public class HowReturn
    {
        [Key]
        public int ID { get; set; }

        [Display(Name = "طريقة الإرجاع")]
        public string Name { get; set; }
    }
}
