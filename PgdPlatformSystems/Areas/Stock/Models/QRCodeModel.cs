using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;


namespace PgdPlatformSystems.Areas.Stock.Models
{
    public class QRCodeModel
    {
        [Display(Name = "QRCode Text")]
        public string QRCodeText { get; set; }
        [Display(Name = "QRCode Image")]
        public string QRCodeText2 { get; set; }
        [Display(Name = "QRCode2 Image2")]
        public string QRCodeImagePath { get; set; }
    }
}
