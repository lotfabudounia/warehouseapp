using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class RequestStatusDetail
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [Display(Name = "حالة الطلب")]
        public string StatusName { get; set; }
    }
}
