using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
   public class AuditCategory
    {
        public int ID { get; set; }
        public string ActionName { get; set; }
        public string TableName { get; set; }
        public string ActionNameEn { get; set; }
        public string ActionDescription { get; set; }
        public string ActionCode { get; set; }
        public string Applications { get; set; }
    }
}
