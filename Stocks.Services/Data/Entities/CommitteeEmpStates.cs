using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class CommitteeEmpStates
    {
            [Key]
            public int ID { get; set; }

            [Required]
            [Display(Name = "الحالة")]
            public string Name { get; set; }

    }
}
