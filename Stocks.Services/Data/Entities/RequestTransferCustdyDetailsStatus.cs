using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Stocks.Services.Data.Entities
{
    public class RequestTransferCustdyDetailsStatus
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "حالة الطلب")]
        public string StatusName { get; set; }
    }
}
