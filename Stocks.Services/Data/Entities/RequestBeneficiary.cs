using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class RequestBeneficiary
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        [Display(Name = "طبيعة مقدم الطلب")]
        public string BeneficiaryName { get; set; }
    }
}
