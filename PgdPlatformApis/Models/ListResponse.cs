using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PgdPlatformApis.Models
{
    public class ListResponse<T>
    {
        public ListResponse() { }
        public string Code { get; set; }
        public IEnumerable<T> data { get; set; }
        public string Message { get; set; }
        public int draw { get; set; }
        public int? recordsFiltered { get; set; }
        public int? recordsTotal { get; set; }
    }
}
