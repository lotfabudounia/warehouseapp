using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class AppTreeModelView
    {
        public string ID { get; set; }

        public string Name { get; set; }
        public string NameN{ get; set; }

        public string AppId { get; set; }

        public virtual List<AppTreeModelView> treejs { get; set; }

    }
}
