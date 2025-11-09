using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformSystems.Services
{
    public class ItemsSHAMEL
    {
        public int ItemId { get; set; }
        public int CategoryId { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public int MinOrderPoint { get; set; }
        public int MaxOrderPoint { get; set; }
        public int OrderPoint { get; set; }
         
        public int Id { get; set; }
        public string Value { get; set; }
    }
}
