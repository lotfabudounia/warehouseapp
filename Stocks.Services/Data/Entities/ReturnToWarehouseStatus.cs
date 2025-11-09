using Microsoft.AspNetCore.Http;
using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class ReturnToWarehouseStatus
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "حالة الطلب")]
        public string Name { get; set; }
    }
}
