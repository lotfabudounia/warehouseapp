using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Data.Entities
{
    public class Verify
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime UpdateAt { get; set; }
        public string UserName { get; set; }
        public bool IsActive { get; set; }
    }
}
