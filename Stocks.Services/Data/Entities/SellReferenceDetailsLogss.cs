using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Stocks.Services.Data.Entities
{
    public class SellReferenceDetailsLogss
    {
        [Key]
        public int ID { get; set; }
         
        public long MasterID { get; set; }
         
        public long DetailsID { get; set; }
         
        public string NationalID { get; set; }
         
        public DateTime CreationDate { get; set; }  
    }
}
