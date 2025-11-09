using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class SettingModel
    {

        [Display(Name = "Keys")]
        public string Keys { get; set; }       
        
        [Display(Name = "ApplicationID")]
        public string ApplicationID { get; set; }       
        
        [Display(Name = "Value")]
        public string Value { get; set; }

        




    }
}
