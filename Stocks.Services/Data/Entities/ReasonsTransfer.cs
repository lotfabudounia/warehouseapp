using Microsoft.AspNetCore.Http;
using Stocks.Services.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text; 

namespace Stocks.Services.Data.Entities
{
    public class ReasonsTransfer
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [Display(Name = "السبب")]
        public string Name { get; set; }
    }
}
