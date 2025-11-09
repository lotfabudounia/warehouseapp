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
    public class ReturnRequestDetailsStatus
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "إسم الحالة")]
        public string Name { get; set; }
         

        [Display(Name = "كود حالة الصنف في جدول الكميات")]
        public int StatusCode { get; set; }
    }
}
