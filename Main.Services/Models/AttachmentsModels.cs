using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Main.Services.Models
{
    public class AttachmentsModels
    {
        public string NatinalId { get; set; }
        public IFormFile File { get; set; }
    }
}
