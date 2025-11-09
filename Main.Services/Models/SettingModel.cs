using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class ChatModel
    {

        public string UserID { get; set; }       
        
        public string UserName { get; set; }       
        public string FullName { get; set; }       
        public string ImagePath { get; set; }       
        
        public bool? IsActive { get; set; }

        




    }
}
