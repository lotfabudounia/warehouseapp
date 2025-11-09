using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class SMSParameters
    {
        public string PhoneNumber { get; set; }
        public string[] PhoneNumbers { get; set; }
        public string MessageBody { get; set; }
    }
}
