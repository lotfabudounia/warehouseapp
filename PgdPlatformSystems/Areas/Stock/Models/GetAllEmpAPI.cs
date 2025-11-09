using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Grpc.Core;
using Microsoft.Extensions.FileSystemGlobbing;
using SixLabors.ImageSharp;
using System.Xml.Linq;

namespace PgdPlatformSystems.Areas.Stock.Models
{
    

    public class GetAllEmpAPI
    {
        public int status_code { get; set; }
        public string message { get; set; }
        public object error { get; set; }
        public Datum[] data { get; set; }
    }

    public class Datum
    {
        public int id { get; set; }
        public string identificationId { get; set; }
        public string name { get; set; }
        public string fatherName { get; set; }
        public string grandFatherName { get; set; }
        public string lastName { get; set; }
        public string familyName { get; set; }
        public int rankId { get; set; }
        public string rankName { get; set; }
        public string mobilePhone { get; set; }
        public string workEmail { get; set; }
        public int departmentId { get; set; }
        public string jobTitle { get; set; }
        public string statusId { get; set; }
        public string statusName { get; set; }
        public bool active { get; set; }
    }
}
