using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class SitesModel
    {

        public int Id { get; set; }       
        
        public int ParentId { get; set; }       
        
        public string Name { get; set; }



        public virtual List<SitesModel> treejs { get; set; }



    }
}
