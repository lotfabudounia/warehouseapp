using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stocks.Services.Data.Entities
{
    public class ItemsImages
    {
        public long Id { get; set; }
        public int CustdyId { get; set; }
        public string ImageForService { get; set; }
        public string ImageItems { get; set; }
        public bool? Active { get; set; }
    }
}
